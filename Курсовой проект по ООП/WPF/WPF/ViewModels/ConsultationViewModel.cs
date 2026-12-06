using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using WPF.Commands;
using WPF.Data;
using WPF.Models;
using WPF.Validation;
using Microsoft.EntityFrameworkCore;

namespace WPF.ViewModels
{
    public class ConsultationViewModel : INotifyPropertyChanged
    {
        private ConsultationRequest _selectedConsultation;
        private string _adminResponse;
        private readonly User _currentUser;

        public string ClientName { get; set; }
        public string Email { get; set; }
        public string Question { get; set; }
        private string _question;

        public ObservableCollection<ConsultationRequest> Consultations { get; } = new ObservableCollection<ConsultationRequest>();

        public ConsultationRequest SelectedConsultation
        {
            get => _selectedConsultation;
            set
            {
                _selectedConsultation = value;
                OnPropertyChanged(nameof(SelectedConsultation));
                // Обновляем AdminResponse при выборе консультации
                AdminResponse = _selectedConsultation?.AdminResponse ?? string.Empty;
            }
        }

        public string AdminResponse
        {
            get => _adminResponse;
            set
            {
                _adminResponse = value;
                OnPropertyChanged();
                // Обновляем ответ в выбранной консультации
                if (SelectedConsultation != null)
                {
                    SelectedConsultation.AdminResponse = value;
                }
            }
        }

        private bool CanProcessConsultation => SelectedConsultation != null;
        private bool CanDeleteConsultation => SelectedConsultation != null;

        public ICommand LoadConsultationsCommand { get; }
        public ICommand ProcessConsultationCommand { get; }
        public ICommand DeleteConsultationCommand { get; }
        public ICommand MarkAsProcessedCommand { get; }
        public bool CanSubmit => !string.IsNullOrWhiteSpace(ClientName) &&
                       !string.IsNullOrWhiteSpace(Email) &&
                       !string.IsNullOrWhiteSpace(Question);

        public ICommand SubmitCommand { get; }
        public ICommand CancelCommand { get; }

        public ConsultationViewModel(User currentUser)
        {
            LoadConsultationsCommand = new RelayCommand(_ => LoadConsultations());
            _currentUser = currentUser;

            ClientName = _currentUser?.FullName ?? "";
            Email = _currentUser?.Email ?? "";

            SubmitCommand = new RelayCommand(Submit, _ => CanSubmit);
            CancelCommand = new RelayCommand(Cancel);
            MarkAsProcessedCommand = new RelayCommand(_ => MarkAsProcessed(), _ => SelectedConsultation != null);
            ProcessConsultationCommand = new RelayCommand(_ => ProcessConsultation(), _ => CanProcessConsultation);
            DeleteConsultationCommand = new RelayCommand(_ => DeleteConsultation(), _ => CanDeleteConsultation);

            LoadConsultations();
        }

        private void Submit(object parameter)
        {
            if (Session.CurrentUser.IsAdmin)
            {
                MessageBox.Show($"Вам нельзя, вы админ",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
                return;
            }
            try
            {
                var request = new ConsultationRequest
                {
                    ClientName = this.ClientName,
                    Email = this.Email,
                    Notes = this.Question, // Здесь сохраняем вопрос клиента в Notes
                    RequestDate = DateTime.Now,
                    UserId = _currentUser.UserId,
                    AdminResponse = string.Empty // Инициализируем пустым ответом
                };

                using (var db = new AppDbContext())
                {
                    db.ConsultationRequests.Add(request);
                    db.SaveChanges();
                }

                MessageBox.Show("Ваша заявка на консультацию успешно отправлена!\nНаш специалист свяжется с вами в ближайшее время.",
                              "Спасибо!",
                              MessageBoxButton.OK,
                              MessageBoxImage.Information);

                CloseWindow(parameter);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка при отправке запроса:\n{ex.Message}",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void Cancel(object parameter)
        {
            CloseWindow(parameter);
        }

        public void LoadConsultations()
        {
            using (var db = new AppDbContext())
            {
                Consultations.Clear();
                foreach (var item in db.ConsultationRequests.OrderByDescending(c => c.RequestDate))
                {
                    Consultations.Add(item);
                }
            }
        }

        private async void ProcessConsultation()
        {
            if (SelectedConsultation == null) return;

            try
            {
                using (var db = new AppDbContext())
                {
                    // Находим консультацию в базе данных
                    var consultation = db.ConsultationRequests.Find(SelectedConsultation.Id);

                    if (consultation != null)
                    {
                        // Сохраняем старые данные перед обновлением
                        var oldNotes = consultation.Notes;

                        // Обновляем только необходимые поля
                        consultation.IsProcessed = true;
                        consultation.AdminResponse = AdminResponse;
                        consultation.Notes = oldNotes; // Восстанавливаем оригинальные данные

                        db.SaveChanges();

                        // Обновляем локальную копию без перезагрузки всей коллекции
                        SelectedConsultation.IsProcessed = true;
                        SelectedConsultation.AdminResponse = AdminResponse;
                        SelectedConsultation.Notes = oldNotes;

                        // Принудительно обновляем привязки
                        OnPropertyChanged(nameof(SelectedConsultation));
                        OnPropertyChanged(nameof(Consultations));

                        MessageBox.Show("Ответ сохранен и отправлен клиенту",
                                      "Успех",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обработки консультации: {ex.Message}",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }
        private async void DeleteConsultation()
        {
            if (SelectedConsultation == null) return;

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить консультацию от {SelectedConsultation.ClientName}?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                using (var db = new AppDbContext())
                {
                    var consultation = await db.ConsultationRequests.FindAsync(SelectedConsultation.Id);
                    if (consultation != null)
                    {
                        db.ConsultationRequests.Remove(consultation);
                        await db.SaveChangesAsync();

                        Consultations.Remove(SelectedConsultation);

                        MessageBox.Show("Консультация успешно удалена",
                                      "Успех",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления консультации: {ex.Message}",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void MarkAsProcessed()
        {
            if (SelectedConsultation == null) return;

            using (var db = new AppDbContext())
            {
                var consultation = db.ConsultationRequests.Find(SelectedConsultation.Id);
                if (consultation != null)
                {
                    consultation.IsProcessed = true;
                    consultation.AdminResponse = AdminResponse; // Сохраняем ответ администратора
                    db.SaveChanges();
                    LoadConsultations();
                    AdminResponse = string.Empty; // Очищаем поле ответа
                }
            }
        }

        private void CloseWindow(object parameter)
        {
            if (parameter is Window window)
            {
                window.DialogResult = true;
                window.Close();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}