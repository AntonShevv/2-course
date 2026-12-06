using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using WPF.Commands;
using WPF.Data;
using WPF.Models;
using WPF.Validation;

namespace WPF.ViewModels
{
    public class PersonalAccountViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<ConsultationRequest> UserConsultations { get; }
                  = new ObservableCollection<ConsultationRequest>();


        private User _currentUser;
        private bool _canSave;
        private string _originalUsername;
        public string OriginalUsername => _originalUsername;

        private bool _isUsernameValid;
        public bool IsUsernameValid
        {
            get => _isUsernameValid;
            set
            {
                _isUsernameValid = value;
                OnPropertyChanged();
            }
        }

        public User CurrentUser
        {
            get => _currentUser;
            set
            {
                _currentUser = value;
                OnPropertyChanged();
            }
        }

        public bool CanSave
        {
            get => _canSave;
            set
            {
                _canSave = value;
                OnPropertyChanged();
            }
        }

        public PersonalAccountViewModel(User user)
        {
            CurrentUser = user;
            _originalUsername = user.Username; 
            IsUsernameValid = true;
            LoadConsultations();
        }
        public void LoadConsultations()
        {
            UserConsultations.Clear();

            using (var db = new AppDbContext())
            {
                var consultations = db.ConsultationRequests
                    .Where(c => c.UserId == CurrentUser.UserId)
                    .OrderByDescending(c => c.RequestDate)
                    .ToList();

                foreach (var consultation in consultations)
                {
                    UserConsultations.Add(consultation);
                }
            }
        }
        public bool ValidateUser(out List<string> errors)
        {
            errors = new List<string>();

            if (string.IsNullOrWhiteSpace(CurrentUser.FullName) ||
                CurrentUser.FullName.Length < 3 ||
                !Regex.IsMatch(CurrentUser.FullName, @"^[а-яА-ЯёЁa-zA-Z\s]+$"))
            {
                errors.Add("Имя должно содержать только буквы и быть не короче 3 символов");
            }

            if (!Regex.IsMatch(CurrentUser.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$") ||
                IsTempEmail(CurrentUser.Email))
            {
                errors.Add("Введите корректный email (запрещены временные почтовые адреса)");
            }

            return !errors.Any();
        }

        private bool IsTempEmail(string email)
        {
            string[] tempDomains = { "temp-mail", "10minutemail", "guerrillamail", "mailinator" };
            return tempDomains.Any(domain => email.Contains(domain));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}