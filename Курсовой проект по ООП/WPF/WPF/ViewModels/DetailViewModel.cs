using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using WPF.Commands;
using WPF.Data;
using WPF.Models;
using WPF.Validation;
using WPF.ViewModels;

namespace WPF.ViewModels
{
    public class DetailViewModel : INotifyPropertyChanged
    {
        private readonly Service _service;
        private readonly MainViewModel _mainViewModel;
        private bool _isProcessing;
        private string _address;

        public Service CurrentService => _service;
        public User CurrentUser => _mainViewModel?.CurrentUser;

        public string Address
        {
            get => _address;
            set
            {
                _address = value;
                OnPropertyChanged(nameof(Address));
            }
        }

        public string Notes { get; set; }

        public ICommand PlaceOrderCommand { get; }

        public DetailViewModel(Service service, MainViewModel mainViewModel)
        {
            _service = service;
            _mainViewModel = mainViewModel;
            PlaceOrderCommand = new RelayCommand(PlaceOrder);
        }

        public string Title => _service?.Title;
        public string ImagePath => _service?.ImagePath;
        public string Description => _service?.Description;
        public double? Rating => _service?.Rating;
        public bool IsAvailable => _service?.IsAvailable ?? false;
        public double? Price => _service?.Price;
        public string Duration => _service?.Duration;

        public int DiscountPercent => _service?.DiscountPercent ?? 0;
        public double DiscountedPrice => _service?.DiscountedPrice ?? 0;
        private async void PlaceOrder(object parameter)
        {
            if (Session.CurrentUser.IsAdmin)
            {
                MessageBox.Show("Администраторы не могут оформлять заказы",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
                return;
            }

            if (CurrentUser == null)
            {
                MessageBox.Show("Пользователь не авторизован", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(Address))
            {
                MessageBox.Show("Укажите адрес на карте", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(Notes))
            {
                MessageBox.Show("Введите примечание", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            _isProcessing = true;

            try
            {
                using (var context = new AppDbContext())
                {
                    var service = context.Services.Find(_service.ServiceId);
                    if (service == null || !service.IsAvailable)
                    {
                        MessageBox.Show("Эта услуга больше недоступна для заказа",
                                      "Ошибка",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Error);
                        return;
                    }
                }

                var allOrders = _mainViewModel.OrderVM.Orders;
                var existingIds = allOrders.Select(o => o.OrderId).OrderBy(id => id).ToList();

                int newOrderId = 1;
                foreach (var id in existingIds)
                {
                    if (id > newOrderId) break;
                    newOrderId = id + 1;
                }

                var newOrder = new Order
                {
                    OrderId = newOrderId,
                    ClientName = CurrentUser.FullName,
                    TitleService = _service.Title,
                    Email = CurrentUser.Email,
                    Notes = Notes,
                    ServiceId = _service.ServiceId,
                    OrderDate = DateTime.Now,
                    UserId = CurrentUser.UserId,
                    Status = "Новый",
                    Adress = Address
                };

                await _mainViewModel.OrderVM.AddOrderAsync(newOrder);

                MessageBox.Show($"Спасибо за заказ, {CurrentUser.FullName}!\nНомер заказа: {newOrder.OrderId}",
                    "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);

                Notes = string.Empty;
                OnPropertyChanged(nameof(Notes));

                if (parameter is Window window)
                {
                    window.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при оформлении заказа: {ex.Message}",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
            finally
            {
                _isProcessing = false;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}