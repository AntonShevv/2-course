using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Newtonsoft.Json;
using Microsoft.EntityFrameworkCore;

using WPF.Models;
using WPF.Commands;
using WPF.Data;
using WPF.db.Repository;
using WPF.db.UnitOfWork;
using WPF.Validation;
namespace WPF.ViewModels
{
        public class OrderViewModel : INotifyPropertyChanged
        {
        private ObservableCollection<Order> _orders;
        private User _currentUser;
        private Order _selectedOrder;
            private string _newStatus;
             private string _selectedStatus;

        public ObservableCollection<string> OrderStatuses { get; } = new ObservableCollection<string>
        {
            "Новый",
            "В обработке",
            "Выполняется",
            "Выполнен",
            "Отменен"
        };
        public ObservableCollection<Order> Orders
        {
            get => _orders;
            set
            {
                _orders = value;
                OnPropertyChanged(nameof(Orders));
                OnPropertyChanged(nameof(FilteredOrders));
                OnPropertyChanged(nameof(UserOrders));
            }
        }

        public Order SelectedOrder
        {
            get => _selectedOrder;
            set
            {
                _selectedOrder = value;
                OnPropertyChanged(nameof(SelectedOrder));
                if (value != null)
                {
                    SelectedStatus = value.Status;
                }
            }
        }
        public User CurrentUser
        {
            get => _currentUser ?? Session.CurrentUser;
            set
            {
                _currentUser = value;
                OnPropertyChanged(nameof(CurrentUser));
                LoadOrders(); 
            }
        }
        private string _selectedStatusFilter = "Все";
        public string SelectedStatusFilter
        {
            get => _selectedStatusFilter;
            set
            {
                _selectedStatusFilter = value;
                OnPropertyChanged(nameof(SelectedStatusFilter));
                OnPropertyChanged(nameof(FilteredOrders));
            }
        }

        public ObservableCollection<string> StatusFilters { get; } = new ObservableCollection<string>
    {
        "Все",
        "Новый",
        "В обработке",
        "Выполняется",
        "Выполнен",
        "Отменен"
    };
        public ObservableCollection<Order> UserOrders
        {
            get
            {
                if (Orders == null || Session.CurrentUser == null)
                    return new ObservableCollection<Order>();

                return new ObservableCollection<Order>(Orders
                    .Where(o => o.UserId == Session.CurrentUser.UserId)
                    .OrderByDescending(o => o.OrderDate));
            }
        }

        public ObservableCollection<Order> FilteredOrders
        {
            get
            {
                if (Orders == null)
                    return new ObservableCollection<Order>();

                var filtered = Orders.AsQueryable();

                if (Session.CurrentUser != null && !Session.CurrentUser.IsAdmin)
                {
                    filtered = filtered.Where(o => o.UserId == Session.CurrentUser.UserId);
                }

                if (SelectedStatusFilter != "Все")
                {
                    filtered = filtered.Where(o => o.Status == SelectedStatusFilter);
                }

                return new ObservableCollection<Order>(filtered.OrderByDescending(o => o.OrderDate));
            }
        }

        public string NewStatus
            {
                get => _newStatus;
                set
                {
                    _newStatus = value;
                    OnPropertyChanged(nameof(NewStatus));
                }
            }
        public ICommand ChangeStatusCommand { get; }
        public ICommand UpdateOrderStatusCommand { get; }
        public ICommand CancelOrderCommand { get; }
        public ICommand RefreshOrdersCommand { get; }
        public OrderViewModel()
            {

            UpdateOrderStatusCommand = new RelayCommand(UpdateOrderStatus, CanUpdateOrderStatus);
            CancelOrderCommand = new RelayCommand(CancelOrder, CanCancelOrder);
            ChangeStatusCommand = new RelayCommand(_ => ChangeStatus(), _ => SelectedOrder != null && !string.IsNullOrEmpty(NewStatus));
            RefreshOrdersCommand = new RelayCommand(_ => LoadOrders());
            LoadOrders();

        }
        private bool CanCancelOrder(object parameter)
        {
            return SelectedOrder != null &&
                   SelectedOrder.Status != "Отменен";
        }

        private void CancelOrder(object parameter)
        {
            if (SelectedOrder == null) return;

            if (MessageBox.Show("Вы уверены, что хотите отменить этот заказ?",
                "Подтверждение отмены",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    using (var context = new AppDbContext())
                    {
                        var orderToCancel = context.Orders.Find(SelectedOrder.OrderId);
                        if (orderToCancel == null) return;

                        orderToCancel.Status = "Отменен";
                        context.SaveChanges();

                        var localOrder = Orders.FirstOrDefault(o => o.OrderId == orderToCancel.OrderId);
                        if (localOrder != null)
                        {
                            localOrder.Status = "Отменен";
                        }
                    }

                    MessageBox.Show("Заказ успешно отменен", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    OnPropertyChanged(nameof(FilteredOrders));
                    OnPropertyChanged(nameof(UserOrders));
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при отмене заказа: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        public string SelectedStatus
        {
            get => _selectedStatus;
            set
            {
                _selectedStatus = value;
                OnPropertyChanged(nameof(SelectedStatus));
                CommandManager.InvalidateRequerySuggested();
            }
        }
        public void LoadOrders()
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    var query = context.Orders
                        .Include(o => o.Service)
                        .Include(o => o.User)
                        .AsQueryable();

                    if (Session.CurrentUser != null && !Session.CurrentUser.IsAdmin)
                    {
                        query = query.Where(o => o.UserId == Session.CurrentUser.UserId);
                    }

                    Orders = new ObservableCollection<Order>(query.OrderByDescending(o => o.OrderDate).ToList());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке заказов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void UpdateOrder(Order order)
        {
            using (var unit = new UnitOfWork(new AppDbContext()))
            {
                unit.Orders.Update(order);
                unit.Complete(); 
            }     
            LoadOrders();
        }
        public void SaveOrders()
        {
            using (var context = new AppDbContext())
            {
                foreach (var order in Orders)
                {
            

                    if (context.Orders.Any(o => o.OrderId == order.OrderId))
                    {
                        var existingOrder = context.Orders.Find(order.OrderId);
                        context.Entry(existingOrder).CurrentValues.SetValues(order);
                    }
                    else
                    { 
                        context.Orders.Add(order);
                    }
                }
                context.SaveChanges();
            }
        }
        private bool CanUpdateOrderStatus(object parameter) =>
                    SelectedOrder != null &&
                    !string.IsNullOrEmpty(SelectedStatus) &&
                    SelectedOrder.Status != SelectedStatus;

        private void UpdateOrderStatus(object parameter)
        {
            if (SelectedOrder == null || SelectedStatus == null) return;

            try
            {
                using (var context = new AppDbContext())
                {
                    var orderToUpdate = context.Orders.Find(SelectedOrder.OrderId);
                    if (orderToUpdate == null) return;

                    orderToUpdate.Status = SelectedStatus;
                    context.SaveChanges();

                    // Обновляем SelectedOrder в коллекции
                    var localOrder = Orders.FirstOrDefault(o => o.OrderId == orderToUpdate.OrderId);
                    if (localOrder != null)
                    {
                        localOrder.Status = SelectedStatus;
                    }
                }

                MessageBox.Show("Статус заказа успешно обновлен", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                OnPropertyChanged(nameof(FilteredOrders));
                OnPropertyChanged(nameof(UserOrders));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении статуса: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        public void ChangeStatus()
            {
                if (SelectedOrder == null)
                {
                    MessageBox.Show("Выберите заказ.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                using (var context = new AppDbContext())
                {
                    var order = context.Orders.FirstOrDefault(o => o.OrderId == SelectedOrder.OrderId);
                    if (order != null)
                    {
                        order.Status = NewStatus;
                        context.SaveChanges();

                        LoadOrders();

                        MessageBox.Show($"Статус заказа №{order.OrderId} обновлён.", "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Заказ не найден в базе данных.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }

                OnPropertyChanged(nameof(Orders));
            }
        public async Task AddOrderAsync(Order order)
        {
            using (var context = new AppDbContext())
            {
                context.Orders.Add(order);
                await context.SaveChangesAsync();
            }
            LoadOrders();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
            protected void OnPropertyChanged(string propertyName) =>
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
  

}