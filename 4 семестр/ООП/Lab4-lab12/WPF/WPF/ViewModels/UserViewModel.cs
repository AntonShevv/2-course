using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Input;
using Newtonsoft.Json;
using WPF.Models;
using WPF.Commands;
using WPF.Data;
using WPF.Validation;
using Microsoft.EntityFrameworkCore;
namespace WPF.ViewModels
{
    public class UserViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<User> _users;
        private User _selectedUser;

        public ObservableCollection<User> Users
        {
            get => _users;
            set
            {
                _users = value;
                OnPropertyChanged(nameof(Users));
            }
        }

        public User SelectedUser
        {
            get => _selectedUser;
            set
            {
                _selectedUser = value;
                OnPropertyChanged(nameof(SelectedUser));
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public ICommand DeleteUserCommand { get; }
        public ICommand ToggleAdminCommand { get; }
        public UserViewModel()
        {
            LoadUsers();
            ToggleAdminCommand = new RelayCommand(ToggleAdminStatus);
            DeleteUserCommand = new RelayCommand(DeleteUser, CanDeleteUser);
        }

        public void LoadUsers()
        {
            using (var context = new AppDbContext())
            {
                Users = new ObservableCollection<User>(context.Users.ToList());
            }
        }
        private bool CanDeleteUser(object parameter) => SelectedUser != null;
        private void DeleteUser(object parameter)
        {
            if (SelectedUser == null) return;

            if (SelectedUser.UserId == Session.CurrentUser?.UserId)
            {
                MessageBox.Show("Вы не можете удалить самого себя!",
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить пользователя {SelectedUser.Username}?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    using (var context = new AppDbContext())
                    {
                        var userToDelete = context.Users
                            .Include(u => u.Orders)
                            .Include(u => u.Reviews)
                            .FirstOrDefault(u => u.UserId == SelectedUser.UserId);

                        if (userToDelete != null)
                        {
                            context.Orders.RemoveRange(userToDelete.Orders);

                            context.Reviews.RemoveRange(userToDelete.Reviews);

                            context.Users.Remove(userToDelete);

                            context.SaveChanges();

                            Users.Remove(SelectedUser);

                            MessageBox.Show("Пользователь успешно удален", "Успех",
                                          MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении пользователя: {ex.Message}",
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ToggleAdminStatus(object parameter)
        {
            if (parameter is User user)
            {
                try
                {
                    using (var context = new AppDbContext())
                    {
                        var dbUser = context.Users.Find(user.UserId);
                        if (dbUser != null)
                        {
                            dbUser.IsAdmin = !dbUser.IsAdmin;
                            context.SaveChanges();

                            user.IsAdmin = dbUser.IsAdmin;

                            MessageBox.Show($"Статус администратора для {dbUser.Username} изменен",
                                          "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при изменении статуса: {ex.Message}",
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    user.IsAdmin = !user.IsAdmin;
                    OnPropertyChanged(nameof(Users));
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
