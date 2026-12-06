using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using WPF.Commands;
using WPF.Data;
using WPF.Models;
using WPF.Validation;

namespace WPF.ViewModels
{
    public class ReviewViewModel : INotifyPropertyChanged
    {
        private Window _currentWindow;
        public Window CurrentWindow
        {
            get => _currentWindow;
            set
            {
                _currentWindow = value;
                OnPropertyChanged(nameof(CurrentWindow));
            }
        }

        private ObservableCollection<Review> _reviews;
        private Review _selectedReview;
        private string _comment;
        private User _currentUser;
        private int _rating;
        private int _serviceId;
        private bool _isEditMode;

        public bool IsEditMode
        {
            get => _isEditMode;
            set
            {
                _isEditMode = value;
                OnPropertyChanged(nameof(IsEditMode));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        public int ServiceId
        {
            get => _serviceId;
            set
            {
                _serviceId = value;
                OnPropertyChanged(nameof(ServiceId));
            }
        }

        public User CurrentUser
        {
            get => _currentUser ?? Session.CurrentUser;
            set
            {
                _currentUser = value;
                OnPropertyChanged(nameof(CurrentUser));
                OnPropertyChanged(nameof(CanUserEdit));
            }
        }

        public bool CanUserEdit => SelectedReview != null &&
                                CurrentUser != null &&
                                (CurrentUser.IsAdmin || SelectedReview.UserId == CurrentUser.UserId);

        public ObservableCollection<Review> Reviews
        {
            get => _reviews;
            set
            {
                _reviews = value;
                OnPropertyChanged(nameof(Reviews));
            }
        }

        public Review SelectedReview
        {
            get => _selectedReview;
            set
            {
                _selectedReview = value;
                OnPropertyChanged(nameof(SelectedReview));
                OnPropertyChanged(nameof(CanUserEdit));
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public string Comment
        {
            get => _comment;
            set
            {
                _comment = value;
                OnPropertyChanged(nameof(Comment));
            }
        }

        public int Rating
        {
            get => _rating;
            set
            {
                _rating = value;
                OnPropertyChanged(nameof(Rating));
            }
        }

        public List<int> RatingValues { get; } = new List<int> { 1, 2, 3, 4, 5 };

        public ICommand AddReviewCommand { get; }
        public ICommand EditReviewCommand { get; }
        public ICommand DeleteReviewCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand RefreshReviewsCommand { get; }
        public ReviewViewModel(User currentUser)
        {
            if (currentUser == null)
            {
                currentUser = Session.CurrentUser;
                if (currentUser == null)
                {
                    MessageBox.Show("Требуется авторизация!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }
            _currentUser = currentUser;
            _reviews = new ObservableCollection<Review>();

            AddReviewCommand = new RelayCommand(AddReview, CanAddReview);
            EditReviewCommand = new RelayCommand(EditReview, CanEditReview);
            DeleteReviewCommand = new RelayCommand(DeleteReview, CanDeleteReview);
            RefreshReviewsCommand = new RelayCommand(_ => LoadReviews());
            SaveCommand = new RelayCommand(SaveReview);
            CancelCommand = new RelayCommand(Cancel);

            LoadReviews();
        }

        private bool CanEditReview(object parameter)
        {
            if (SelectedReview == null || CurrentUser == null)
                return false;

            return CurrentUser.IsAdmin || SelectedReview.UserId == CurrentUser.UserId;
        }

        private bool CanDeleteReview(object parameter)
        {
            if (SelectedReview == null || CurrentUser == null)
                return false;

            return CurrentUser.IsAdmin || SelectedReview.UserId == CurrentUser.UserId;
        }
        public void LoadReviews()
        {
            try
            {
                using var context = new AppDbContext();
                var reviews = context.Reviews
                    .Include(r => r.User)  
                    .Include(r => r.Service) 
                    .Where(r => !r.IsBlocked)
                    .OrderByDescending(r => r.ReviewDate)
                    .AsNoTracking()
                    .ToList();

       
                foreach (var review in reviews)
                {
                    if (review.User == null)
                    {
                        review.User = context.Users
                            .AsNoTracking()
                            .FirstOrDefault(u => u.UserId == review.UserId);
                    }
                    if (review.Service == null)
                    {
                        review.Service = context.Services
                            .AsNoTracking()
                            .FirstOrDefault(s => s.ServiceId == review.ServiceId);
                    }
                }

                Reviews = new ObservableCollection<Review>(reviews);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке отзывов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddReview(object parameter)
        {
            if (CurrentUser == null || CurrentUser.UserId == 0)
            {
                MessageBox.Show("Для добавления отзыва необходимо авторизоваться", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            IsEditMode = false;
            Comment = string.Empty;
            Rating = 5;
            ServiceId = 0;

            var window = new ReviewWindow(this)
            {
                Title = "Добавить отзыв",
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            window.ShowDialog();
        }

        private void EditReview(object parameter)
        {
            if (SelectedReview == null) return;

            if (!CanEditReview(null))
            {
                MessageBox.Show("Нет прав для редактирования этого отзыва", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            IsEditMode = true;
            Comment = SelectedReview.Comment;
            Rating = SelectedReview.Rating;

            var window = new ReviewWindow(this)
            {
                Title = "Редактировать отзыв",
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            window.ShowDialog();
        }

        private bool CanAddReview(object parameter)
        {
            return CurrentUser != null && !CurrentUser.IsAdmin;
        }

        private void UpdateServiceRating(int serviceId)
        {
            try
            {
                using var db = new AppDbContext();
                var service = db.Services.Include(s => s.Reviews)
                                       .FirstOrDefault(s => s.ServiceId == serviceId);

                if (service != null)
                {
                    if (service.Reviews.Any())
                    {
                        service.Rating = service.Reviews.Average(r => r.Rating);
                    }
                    else
                    {
                        service.Rating = 0;
                    }

                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении рейтинга услуги: {ex.Message}",
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveReview(object parameter)
        {
            if (CurrentUser == null || string.IsNullOrWhiteSpace(Comment) ||
                (IsEditMode && SelectedReview == null))
            {
                MessageBox.Show("Проверьте все поля перед отправкой отзыва.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using var db = new AppDbContext();

                if (IsEditMode)
                {
                    var dbReview = db.Reviews.Find(SelectedReview.ReviewId);
                    if (dbReview == null) return;

                    if (dbReview.ServiceId != SelectedReview.ServiceId)
                    {
                        MessageBox.Show("Нельзя изменять ID услуги!", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    if (!CurrentUser.IsAdmin && dbReview.UserId != CurrentUser.UserId)
                    {
                        MessageBox.Show("Нет прав для редактирования этого отзыва", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    dbReview.Comment = Comment;
                    dbReview.Rating = Rating;
                    dbReview.ReviewDate = DateTime.Now;

                    db.SaveChanges();
                    UpdateServiceRating(dbReview.ServiceId);
                }
                else
                {
                    bool hasOrdered = db.Orders.Any(o => o.UserId == CurrentUser.UserId && o.ServiceId == ServiceId);
                    if (!hasOrdered)
                    {
                        MessageBox.Show("Вы можете оставить отзыв только на услуги, которые вы заказывали.", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    bool hasReviewed = db.Reviews.Any(r => r.UserId == CurrentUser.UserId && r.ServiceId == ServiceId);
                    if (hasReviewed)
                    {
                        MessageBox.Show("Вы уже оставляли отзыв для этой услуги.", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    var review = new Review
                    {
                        Comment = Comment,
                        Rating = Rating,
                        UserId = CurrentUser.UserId,
                        ServiceId = ServiceId,
                        ReviewDate = DateTime.Now,
                        IsBlocked = false
                    };

                    db.Reviews.Add(review);
                    db.SaveChanges();
                    UpdateServiceRating(ServiceId);
                    Reviews.Insert(0, review);
                }

                CurrentWindow.DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteReview(object parameter)
        {
            if (SelectedReview == null) return;

            if (!CanDeleteReview(null))
            {
                MessageBox.Show("Нет прав для удаления этого отзыва", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show("Удалить отзыв?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;

            try
            {
                int serviceId = SelectedReview.ServiceId;

                using var context = new AppDbContext();
                var review = context.Reviews.Find(SelectedReview.ReviewId);
                if (review != null)
                {
                    if (!CurrentUser.IsAdmin && review.UserId != CurrentUser.UserId)
                    {
                        MessageBox.Show("Нет прав для удаления этого отзыва", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    context.Reviews.Remove(review);
                    context.SaveChanges();
                    Reviews.Remove(SelectedReview);
                    UpdateServiceRating(serviceId);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel(object parameter)
        {
            CurrentWindow.DialogResult = false;
        }
    }
}