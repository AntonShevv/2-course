using Microsoft.Win32;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using WPF.Commands;
using WPF.Models;
using System.Collections.Generic;
using System.Linq;

namespace WPF.ViewModels
{
    public class ServiceEditViewModel : INotifyPropertyChanged
    {
        private readonly Service _service;
        private readonly Window _window;
        private Dictionary<string, string> _errors = new Dictionary<string, string>();

        public Service Service => _service;
        public bool HasErrors => _errors.Any();

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand BrowseImageCommand { get; }

        public ServiceEditViewModel(Service service, Window window = null)
        {
            _service = service;
            _window = window;

            SaveCommand = new RelayCommand(Save, CanSave);
            CancelCommand = new RelayCommand(Cancel);
            BrowseImageCommand = new RelayCommand(BrowseImage);
        }

        private bool CanSave(object parameter) => !HasErrors;

        private void Save(object parameter)
        {
            if (!Validate())
            {
                MessageBox.Show("Исправьте ошибки перед сохранением", "Ошибка",
                               MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _window.DialogResult = true;
            _window.Close();
        }

        private bool Validate()
        {
            _errors.Clear();

            if (string.IsNullOrWhiteSpace(Service.Title))
                _errors[nameof(Service.Title)] = "Название услуги обязательно";
            else if (Service.Title.Length > 100)
                _errors[nameof(Service.Title)] = "Название не должно превышать 100 символов";

            if (string.IsNullOrWhiteSpace(Service.Description))
                _errors[nameof(Service.Description)] = "Описание обязательно";
            else if (Service.Description.Length > 500)
                _errors[nameof(Service.Description)] = "Описание не должно превышать 500 символов";

            if (string.IsNullOrWhiteSpace(Service.Category))
                _errors[nameof(Service.Category)] = "Укажите категорию";

            if (Service.Price <= 0)
                _errors[nameof(Service.Price)] = "Цена должна быть больше 0";

            if (string.IsNullOrWhiteSpace(Service.Duration))
                _errors[nameof(Service.Duration)] = "Укажите срок выполнения";

            if (Service.Rating < 0 || Service.Rating > 5)
                _errors[nameof(Service.Rating)] = "Рейтинг должен быть от 1 до 5";

            OnPropertyChanged(nameof(HasErrors));
            return !HasErrors;
        }
        public List<string> Categories { get; } = new List<string>
{
    "Бани и сауны",
    "Кровельные работы",
    "Ремонт квартир",
    "Сантехника",
    "Строительство домов",
    "Фундамент",
    "Электрика"
};
        private void Cancel(object parameter)
        {
            _window.DialogResult = false;
            _window.Close();
        }

        private void BrowseImage(object parameter)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Image files (*.jpg, *.jpeg, *.png)|*.jpg;*.jpeg;*.png",
                Title = "Выберите изображение услуги"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                Service.ImagePath = openFileDialog.FileName;
                OnPropertyChanged(nameof(Service));
               
            }
        }

        public string this[string columnName]
        {
            get
            {
                if (_errors.ContainsKey(columnName))
                    return _errors[columnName];
                return null;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}