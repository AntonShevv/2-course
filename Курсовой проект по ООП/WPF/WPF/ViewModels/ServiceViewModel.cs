using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Input;
using Newtonsoft.Json;
using WPF.Models;
using WPF.Commands;
using WPF.Data;
using System.Data.Entity; 
using WPF.db.Repository;
namespace WPF.ViewModels
{
    public class ServiceViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<Service> _services;
        private Service _selectedService;

        public ObservableCollection<Service> Services
        {
            get => _services;
            set
            {
                _services = value;
                OnPropertyChanged(nameof(Services));
            }
        }

        public Service SelectedService
        {
            get => _selectedService;
            set
            {
                _selectedService = value;
                OnPropertyChanged(nameof(SelectedService));
                CommandManager.InvalidateRequerySuggested();
            }
        }


        public ICommand AddServiceCommand { get; }
        public ICommand EditServiceCommand { get; }
        public ICommand DeleteServiceCommand { get; }
        public ICommand RefreshServicesCommand { get; }

        public ServiceViewModel()
        {
            LoadServices();
            AddServiceCommand = new RelayCommand(AddService);
            EditServiceCommand = new RelayCommand(EditService, CanEditService);
            DeleteServiceCommand = new RelayCommand(DeleteService, CanDeleteService);
            RefreshServicesCommand = new RelayCommand(_ => LoadServices());
        }

        private bool CanEditService(object parameter) => SelectedService != null;
        private bool CanDeleteService(object parameter) => SelectedService != null;

        public void LoadServices()
        {
            using (var context = new AppDbContext())
            {
                Services = new ObservableCollection<Service>(context.Services.ToList());
                OnPropertyChanged(nameof(Services));
            }
        }

        private void AddService(object parameter)
        {
            var window = new ServiceEditWindow(new Service());
            if (window.ShowDialog() == true && window.Service != null)
            {
                try
                {
                    using (var context = new AppDbContext())
                    {
                        context.Services.Add(window.Service);
                        context.SaveChanges();
                        LoadServices();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении услуги: {ex.Message}",
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void EditService(object parameter)
        {
            if (SelectedService == null) return;

            var window = new ServiceEditWindow(new Service
            {
                ServiceId = SelectedService.ServiceId,
                Title = SelectedService.Title,
                Description = SelectedService.Description,
                ImagePath = SelectedService.ImagePath,
                Price = SelectedService.Price,
                Rating = SelectedService.Rating,
                Duration = SelectedService.Duration,
                IsAvailable = SelectedService.IsAvailable,
                Category = SelectedService.Category,         
                DiscountPercent = SelectedService.DiscountPercent 
            });
            if (window.ShowDialog() == true && window.Service != null)
            {
                try
                {
                    using (var context = new AppDbContext())
                    {
                        var service = context.Services.Find(SelectedService.ServiceId);
                        if (service != null)
                        {
                            service.Title = window.Service.Title;
                            service.Description = window.Service.Description;
                            service.ImagePath = window.Service.ImagePath;
                            service.Price = window.Service.Price;
                            service.Rating = window.Service.Rating;
                            service.Duration = window.Service.Duration;
                            service.IsAvailable = window.Service.IsAvailable;
                            service.Category = window.Service.Category;        
                            service.DiscountPercent = window.Service.DiscountPercent; 
                            context.SaveChanges();
                            LoadServices();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении изменений: {ex.Message}",
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        private void DeleteService(object parameter)
        {
            if (SelectedService == null) return;

            if (MessageBox.Show("Вы уверены, что хотите удалить эту услугу?",
                              "Подтверждение",
                              MessageBoxButton.YesNo,
                              MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                using (var context = new AppDbContext())
                {
                    var service = context.Services.Find(SelectedService.ServiceId);
                    if (service != null)
                    {
                        context.Services.Remove(service);
                        context.SaveChanges();
                        LoadServices();
                    }
                }
            }
        }
        public async Task UpdateServiceAsync(Service service)
        {
            using (var context = new AppDbContext())
            {
                context.Entry(service).State = EntityState.Modified;
                await context.SaveChangesAsync();
            }
            LoadServices();
        }

        public void SaveServices()
        {
            using (var context = new AppDbContext())
            {
                foreach (var service in Services)
                {
                    var existing = context.Services.Find(service.ServiceId);
                    if (existing != null)
                    {
                        context.Entry(existing).CurrentValues.SetValues(service);
                    }
                    else
                    {
                        context.Services.Add(service);
                    }
                }
                context.SaveChanges();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}