using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using WPF.Commands;
using WPF.Models;
using WPF.Converters;
using System.Runtime.CompilerServices;
using WPF.Validation;
using WPF.ViewModels;

namespace WPF.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ICommand LogoutCommand { get; }
        public ICommand AddReviewCommand { get; }
        public ICommand RefreshUserOrdersCommand => new RelayCommand(_ => _orderVM.LoadOrders());
        public ICommand ChangeOrderStatusCommand { get; }
        public ICommand AddServiceCommand { get; }
        public ICommand EditServiceCommand { get; }
        public ICommand DeleteServiceCommand { get; }
        public ICommand DeleteReviewCommand { get; }
        public ICommand BlockReviewCommand { get; }
        public ICommand UpdateOrderStatusCommand { get; }
        public ICommand DeleteUserCommand { get; }
        public ICommand OpenProductDetailsCommand { get; }
        public ICommand OpenPersonalAccountCommand { get; }

        public ICommand RequestConsultationCommand { get; }



        public ConsultationViewModel ConsultationVM { get; }



        private readonly ServiceViewModel _serviceVM;
        private readonly OrderViewModel _orderVM;
        private readonly ReviewViewModel _reviewVM;
        private readonly UserViewModel _userVM;
        private void ResetFilters()
        {
            SearchText = string.Empty;
            SelectedCategory = null;
            MinPrice = null;
            MaxPrice = null;
            AvailableOnly = false;
            DiscountedOnly = false;
            SelectedRatingFilter = RatingFilters.First();
        }
        public MainViewModel()
        {
            _orderVM = new OrderViewModel();
            _userVM = new UserViewModel();
            _reviewVM = new ReviewViewModel (CurrentUser = Session.CurrentUser );
            ConsultationVM = new ConsultationViewModel(CurrentUser = Session.CurrentUser);
            _serviceVM = new ServiceViewModel();
            _serviceVM.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(ServiceViewModel.Services))
                {
                    OnPropertyChanged(nameof(FilteredProducts));
                }
            };
            ResetFiltersCommand = new RelayCommand(_ => ResetFilters());
            SelectedRatingFilter = RatingFilters.First();

            Categories = new ObservableCollection<string>(
                ServiceVM.Services.Select(s => s.Category).Distinct().OrderBy(c => c));
            LoadData();
            LoadInitialData();

            RequestConsultationCommand = new RelayCommand(RequestConsultation);

            ChangeOrderStatusCommand = new RelayCommand(ChangeOrderStatus, CanChangeOrderStatus);
            AddServiceCommand = new RelayCommand(AddService);
            EditServiceCommand = new RelayCommand(EditService, CanEditService);
            DeleteServiceCommand = new RelayCommand(DeleteService, CanDeleteService);
            DeleteReviewCommand = new RelayCommand(DeleteReview, CanDeleteReview);
            BlockReviewCommand = new RelayCommand(BlockReview, CanBlockReview);
            DeleteUserCommand = new RelayCommand(DeleteUser, CanDeleteUser);
            OpenProductDetailsCommand = new RelayCommand(OpenProductDetails);
            OpenPersonalAccountCommand = new RelayCommand(OpenPersonalAccount);

            LogoutCommand = new RelayCommand(Logout);
        }

        public ServiceViewModel ServiceVM => _serviceVM;
        public OrderViewModel OrderVM => _orderVM;
        public ReviewViewModel ReviewVM => _reviewVM;
        public UserViewModel UserVM => _userVM;
        private double? _minPrice;
        public double? MinPrice
        {
            get => _minPrice;
            set
            {
                _minPrice = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(FilteredProducts));
            }
        }

        private double? _maxPrice;
        public double? MaxPrice
        {
            get => _maxPrice;
            set
            {
                _maxPrice = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(FilteredProducts));
            }
        }

        private bool _availableOnly;
        public bool AvailableOnly
        {
            get => _availableOnly;
            set
            {
                _availableOnly = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(FilteredProducts));
            }
        }

        private bool _discountedOnly;
        public bool DiscountedOnly
        {
            get => _discountedOnly;
            set
            {
                _discountedOnly = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(FilteredProducts));
            }
        }

        private KeyValuePair<string, double> _selectedRatingFilter;
        public KeyValuePair<string, double> SelectedRatingFilter
        {
            get => _selectedRatingFilter;
            set
            {
                _selectedRatingFilter = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(FilteredProducts));
            }
        }

        public Dictionary<string, double> RatingFilters { get; } = new Dictionary<string, double>
        {
            {"Все рейтинги", 0},
            {"Рейтинг от 4", 4},
            {"Рейтинг от 3", 3},
            {"Рейтинг от 2", 2}
        };

        public ICommand ResetFiltersCommand { get; }
        private void LoadData()
        {
            _serviceVM.LoadServices();
            _orderVM.LoadOrders();
            _userVM.LoadUsers();
            _reviewVM.LoadReviews();
        }
      
        private ObservableCollection<string> _floorTypes = new ObservableCollection<string>
    {
        "Все",
        "Одноэтажный",
        "Двухэтажный"
    };

        public ObservableCollection<string> FloorTypes => _floorTypes;

        private string _selectedFloorType = "Все";
        public string SelectedFloorType
        {
            get => _selectedFloorType;
            set
            {
                _selectedFloorType = value;
                OnPropertyChanged(nameof(SelectedFloorType));
                OnPropertyChanged(nameof(FilteredProducts));
            }
        }
        private void Logout(object parameter)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();

            Application.Current.Windows.OfType<MainWindow>().FirstOrDefault()?.Close();
        }
        private void OpenPersonalAccount(object parameter)
        {
            try
            {
                if (CurrentUser == null)
                {
                    MessageBox.Show("User data is not available", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var accountWindow = new PersonalAccountWindow();

                if (Application.Current.MainWindow != null && Application.Current.MainWindow.IsLoaded)
                {
                    accountWindow.Owner = Application.Current.MainWindow;
                }

                accountWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening personal account: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void LoadInitialData()
        {
        
            SelectedLanguage = "ru-RU";
        }

        public Dictionary<string, CultureInfo> Languages { get; } = new Dictionary<string, CultureInfo>
        {
            ["en-US"] = new CultureInfo("en-US"),
            ["ru-RU"] = new CultureInfo("ru-RU")
        };

        private User _currentUser;
        public User CurrentUser
        {
            get => _currentUser;
            set
            {
                _currentUser = value;
                OnPropertyChanged(nameof(CurrentUser));
                OnPropertyChanged(nameof(IsAdmin));
            }
        }

        public bool IsAdmin => CurrentUser?.IsAdmin ?? false;

        private string _selectedLanguage;
        public string SelectedLanguage
        {
            get => _selectedLanguage;
            set
            {
                if (_selectedLanguage != value)
                {
                    _selectedLanguage = value;
                    ChangeLanguage(value);
                    OnPropertyChanged(nameof(SelectedLanguage));
                }
            }
        }

        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged(nameof(SearchText));
                OnPropertyChanged(nameof(IsSearchTextEmpty));
                OnPropertyChanged(nameof(FilteredProducts));
            }
        }

        public bool IsSearchTextEmpty => string.IsNullOrEmpty(SearchText);

     

        private object _selectedService;
        public object SelectedService
        {
            get => _selectedService;
            set
            {
                _selectedService = value;
                OnPropertyChanged((string)SelectedService);
            }
        }

        private object _selectedOrder;
        public object SelectedOrder
        {
            get => _selectedOrder;
            set
            {
                _selectedOrder = value;
                OnPropertyChanged((string)SelectedOrder); 
            }
        }

        private object _selectedUser;

        public object SelectedUser
        {
            get => _selectedUser;
            set
            {
                _selectedUser = value;
                OnPropertyChanged((string)SelectedUser); 
            }
        }

        private string _selectedCategory;
        public string SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                _selectedCategory = value;
                OnPropertyChanged(nameof(SelectedCategory));
                OnPropertyChanged(nameof(FilteredProducts));
            }
        }

        public ObservableCollection<string> Categories { get; } = new ObservableCollection<string>();
        public ObservableCollection<string> OrderStatuses { get; } = new ObservableCollection<string>
        {
            "Новый",
            "В обработке",
            "Выполняется",
            "Выполнен",
            "Отменен"
        };

        public ObservableCollection<Service> FilteredProducts
        {
            get
            {
                if (ServiceVM?.Services == null)
                    return new ObservableCollection<Service>();

                var filtered = ServiceVM.Services.AsEnumerable();

                if (!string.IsNullOrEmpty(SearchText))
                {
                    filtered = filtered.Where(s =>
                        s.Title.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                        s.Description.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                        s.Category.Contains(SearchText, StringComparison.OrdinalIgnoreCase));
                }

                if (!string.IsNullOrEmpty(SelectedCategory))
                {
                    filtered = filtered.Where(s => s.Category == SelectedCategory);
                }

               if (MinPrice.HasValue)
                {
                    filtered = filtered.Where(s => s.DiscountedPrice >= MinPrice.Value);
                }
                if (MaxPrice.HasValue)
                {
                    filtered = filtered.Where(s => s.DiscountedPrice <= MaxPrice.Value);
                }

                if (AvailableOnly)
                {
                    filtered = filtered.Where(s => s.IsAvailable);
                }

                if (DiscountedOnly)
                {
                    filtered = filtered.Where(s => s.DiscountPercent > 0);
                }

                if (SelectedRatingFilter.Value > 0)
                {
                    filtered = filtered.Where(s => s.Rating >= SelectedRatingFilter.Value);
                }

                filtered = filtered
                    .OrderByDescending(s => s.Rating)
                    .ThenBy(s => s.DiscountedPrice);
              
                return new ObservableCollection<Service>(filtered);
            }
        }

        #region Command Methods

        private void ChangeLanguage(string languageCode)
        {
            try
            {
                if (Languages.TryGetValue(languageCode, out var culture))
                {
                    Thread.CurrentThread.CurrentCulture = culture;
                    Thread.CurrentThread.CurrentUICulture = culture;

                    var dictionaries = Application.Current.Resources.MergedDictionaries;
                    var languageDict = dictionaries.FirstOrDefault(d =>
                        d.Source != null &&
                        (d.Source.OriginalString.Contains("lang.en-US.xaml") ||
                         d.Source.OriginalString.Contains("lang.ru-RU.xaml")));

                    if (languageDict != null)
                    {
                        dictionaries.Remove(languageDict);
                    }

                    var newDict = new ResourceDictionary();
                    newDict.Source = languageCode == "ru-RU"
                        ? new Uri("/Resources/Languages/lang.ru-RU.xaml", UriKind.Relative)
                        : new Uri("/Resources/Languages/lang.en-US.xaml", UriKind.Relative);

                    dictionaries.Add(newDict);

                    OnPropertyChanged(nameof(FilteredProducts));
                    CommandManager.InvalidateRequerySuggested();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при смене языка: {ex.Message}");
            }
        }


        private void AddService(object parameter)
        {
        }

        private bool CanEditService(object parameter) => ServiceVM.SelectedService != null;

        private void EditService(object parameter)
        {
            var serviceWindow = new ServiceEditWindow(ServiceVM.SelectedService);
            if (serviceWindow.ShowDialog() == true)
            {
                ServiceVM.SaveServices();
                LoadInitialData(); 
                OnPropertyChanged(nameof(FilteredProducts));
            }
        }

        private bool CanDeleteService(object parameter) => ServiceVM.SelectedService != null;

        private void DeleteService(object parameter)
        {
            if (MessageBox.Show("Вы уверены, что хотите удалить этот сервис?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                ServiceVM.Services.Remove(ServiceVM.SelectedService);
                ServiceVM.SaveServices();
                LoadInitialData(); 
                OnPropertyChanged(nameof(FilteredProducts));
            }
        }
        private void RequestConsultation(object parameter)
        {
          if (parameter is Service selectedService)
            {
                var consultationWindow = new ConsultationWindow();
                consultationWindow.Owner = Application.Current.MainWindow;
                consultationWindow.ShowDialog();
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите услугу для консультации",
                    "Услуга не выбрана",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }
        private bool CanDeleteReview(object parameter) => ReviewVM.SelectedReview != null;

        private void DeleteReview(object parameter)
        {
           
        }

        private bool CanBlockReview(object parameter) => ReviewVM.SelectedReview != null;

        private void BlockReview(object parameter)
        {
          
        }

        private bool CanDeleteUser(object parameter) => UserVM.SelectedUser != null;

        private void DeleteUser(object parameter)
        {
          
        }

        private void OpenProductDetails(object parameter)
        {
            if (parameter is MainViewModel mainViewModel && ServiceVM.SelectedService != null)
            {
                var detailsWindow = new DetailWindow(ServiceVM.SelectedService, mainViewModel);
                detailsWindow.ShowDialog();
            }
        }

        #endregion

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private int _selectedOrderId;
        public int SelectedOrderId
        {
            get => _selectedOrderId;
            set
            {
                _selectedOrderId = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanChangeOrderStatus));
            }
        }

        private string _selectedOrderStatus;
        public string SelectedOrderStatus
        {
            get => _selectedOrderStatus;
            set
            {
                _selectedOrderStatus = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CanChangeOrderStatus));
            }
        }

        private bool CanChangeOrderStatus(object parameter) =>
     SelectedOrderId > 0 && !string.IsNullOrEmpty(SelectedOrderStatus);

        private void ChangeOrderStatus(object parameter)
        {
            try
            {
                var order = _orderVM.Orders.FirstOrDefault(o => o.OrderId == SelectedOrderId);

                if (order == null)
                {
                    MessageBox.Show("Заказ с указанным ID не найден", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                order.Status = SelectedOrderStatus;
                _orderVM.UpdateOrder(order);

                MessageBox.Show("Статус заказа успешно изменен", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при изменении статуса: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

    }
}


