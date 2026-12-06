using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using WPF.Data;
using WPF.Models;
using WPF.Resources.Cursors;
using WPF.Resources.Languages;
using WPF.Validation;
using WPF.ViewModels;


namespace WPF
{
    public partial class PersonalAccountWindow : Window
    {
        private PersonalAccountViewModel _viewModel;
        private bool _initialLoad = true;

        public PersonalAccountWindow()
        {
            InitializeComponent();
            this.Cursor = CursorSet.SetCursor();

            if (Session.CurrentUser == null)
            {
                MessageBox.Show("Ошибка: пользователь не авторизован.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                this.Close();
                return;
            }

            _viewModel = new PersonalAccountViewModel(Session.CurrentUser);
            DataContext = _viewModel;
            Loaded += (s, e) => FullNameTextBox.Focus();
        }

        private void UsernameTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string username = UsernameTextBox.Text.Trim();

            if (_initialLoad && username == _viewModel.CurrentUser.Username)
            {
                _initialLoad = false;
                _viewModel.IsUsernameValid = true;
                ClearValidation(UsernameTextBox, UsernameError);
                return;
            }

            _viewModel.IsUsernameValid = false;

            if (username.Length < 3)
            {
                SetValidationError(UsernameTextBox, UsernameError, "Логин должен быть не короче 3 символов");
                return;
            }

            if (!Regex.IsMatch(username, @"^[a-zA-Z0-9_]+$"))
            {
                SetValidationError(UsernameTextBox, UsernameError, "Логин может содержать только буквы, цифры и подчеркивание");
                return;
            }

            if (username == _viewModel.OriginalUsername)
            {
                _viewModel.IsUsernameValid = true;
                ClearValidation(UsernameTextBox, UsernameError);
                return;
            }

            using (var db = new AppDbContext())
            {
                bool usernameExists = db.Users.Any(u =>
                    u.Username == username &&
                    u.UserId != _viewModel.CurrentUser.UserId);

                if (usernameExists)
                {
                    SetValidationError(UsernameTextBox, UsernameError, "Этот логин уже занят");
                    return;
                }
            }

            _viewModel.IsUsernameValid = true;
            ClearValidation(UsernameTextBox, UsernameError);
            UpdateSaveButtonState();
        }
        private void FullNameTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string name = FullNameTextBox.Text.Trim();
            if (name.Length >= 3 && Regex.IsMatch(name, @"^[а-яА-ЯёЁa-zA-Z\s]+$"))
            {
                ClearValidation(FullNameTextBox, FullNameError);
            }
            else
            {
                SetValidationError(FullNameTextBox, FullNameError, "ФИО должно содержать только буквы и быть не короче 3 символов");
            }
            UpdateSaveButtonState();
        }

        private void EmailTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string email = EmailTextBox.Text.Trim();
            if (Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$") && !IsTempEmail(email))
            {
                ClearValidation(EmailTextBox, EmailError);
            }
            else
            {
                SetValidationError(EmailTextBox, EmailError, "Введите корректный email");
            }
            UpdateSaveButtonState();
        }

        private bool IsTempEmail(string email)
        {
            string[] tempDomains = { "temp-mail", "10minutemail", "guerrillamail", "mailinator" };
            return tempDomains.Any(domain => email.Contains(domain));
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            ValidatePassword();
            UpdateSaveButtonState();
        }

        private void ConfirmPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            ValidatePassword();
            UpdateSaveButtonState();
        }

        private void ValidatePassword()
        {
            string password = NewPasswordBox.Password;
            string confirmPassword = ConfirmPasswordBox.Password;

            if (string.IsNullOrEmpty(password))
            {
                ClearValidation(NewPasswordBox, PasswordError);
                ClearValidation(ConfirmPasswordBox, ConfirmPasswordError);
                return;
            }

            var hasNumber = new Regex(@"[0-9]");
            var hasUpperChar = new Regex(@"[A-Z]");
            var hasSpecialChar = new Regex(@"[!@#$%^&*()_+=\[{\]};:<>|./?,-]");
            var isStrongPassword = password.Length >= 8 &&
                                 hasNumber.IsMatch(password) &&
                                 hasUpperChar.IsMatch(password) &&
                                 hasSpecialChar.IsMatch(password);

            if (isStrongPassword && !IsWeakPassword(password))
            {
                ClearValidation(NewPasswordBox, PasswordError);
            }
            else
            {
                SetValidationError(NewPasswordBox, PasswordError, "Пароль должен быть не короче 8 символов, содержать 1 заглавную букву, 1 цифру и 1 спецсимвол");
            }

            if (password == confirmPassword)
            {
                ClearValidation(ConfirmPasswordBox, ConfirmPasswordError);
            }
            else
            {
                SetValidationError(ConfirmPasswordBox, ConfirmPasswordError, "Пароли не совпадают");
            }
        }

        private bool IsWeakPassword(string password)
        {
            string[] weakPasswords = { "12345678", "password", "qwerty", "111111", "admin123" };
            return weakPasswords.Contains(password.ToLower());
        }

        private void UpdateSaveButtonState()
        {
            bool hasErrors = !string.IsNullOrEmpty(UsernameError.Text) ||
                           !string.IsNullOrEmpty(FullNameError.Text) ||
                           !string.IsNullOrEmpty(EmailError.Text) ||
                           !string.IsNullOrEmpty(PasswordError.Text) ||
                           !string.IsNullOrEmpty(ConfirmPasswordError.Text);

            bool hasPasswordChanges = !string.IsNullOrEmpty(NewPasswordBox.Password);

            _viewModel.CanSave = !hasErrors &&
                               (!hasPasswordChanges ||
                               (NewPasswordBox.Password == ConfirmPasswordBox.Password));
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_viewModel.ValidateUser(out var errors))
            {
                MessageBox.Show(string.Join("\n", errors), "Ошибки ввода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!string.IsNullOrEmpty(NewPasswordBox.Password) &&
                NewPasswordBox.Password != ConfirmPasswordBox.Password)
            {
                MessageBox.Show("Пароли не совпадают", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                using (var db = new AppDbContext())
                {
                    var user = db.Users.Find(_viewModel.CurrentUser.UserId);
                    if (user != null)
                    {
                        user.Username = _viewModel.CurrentUser.Username;
                        user.FullName = _viewModel.CurrentUser.FullName;
                        user.Email = _viewModel.CurrentUser.Email;

                        if (!string.IsNullOrEmpty(NewPasswordBox.Password))
                        {
                            user.PasswordHash = PasswordHasher.Hash(NewPasswordBox.Password);
                        }

                        db.SaveChanges();
                        Session.CurrentUser = user;

                        MessageBox.Show("Данные успешно сохранены!", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);

                        NewPasswordBox.Clear();
                        ConfirmPasswordBox.Clear();
                        UpdateSaveButtonState();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SetValidationError(Control control, TextBlock errorBlock, string message)
        {
            if (control is TextBox || control is PasswordBox)
            {
                control.BorderBrush = Brushes.Red;
                control.BorderThickness = new Thickness(0, 0, 0, 2); 
            }
            else
            {
                control.BorderBrush = Brushes.Red;
                control.BorderThickness = new Thickness(2);
            }
            errorBlock.Text = message;
        }

        private void ClearValidation(Control control, TextBlock errorBlock)
        {
            if (control is TextBox || control is PasswordBox)
            {
                control.BorderBrush = Brushes.Gray;
                control.BorderThickness = new Thickness(0, 0, 0, 1);
            }
            else
            {
                control.ClearValue(BorderBrushProperty);
                control.ClearValue(BorderThicknessProperty);
            }
            errorBlock.Text = "";
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void ThemeButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            button.ContextMenu.IsEnabled = true;
            button.ContextMenu.PlacementTarget = button;
            button.ContextMenu.Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom;
            button.ContextMenu.IsOpen = true;
        }
        private void ThemeMenuItem_Click(object sender, RoutedEventArgs e)
        {
            var menuItem = (MenuItem)sender;
            string theme = menuItem.Tag.ToString();

            switch (theme)
            {
                case "Light":
                    ApplyTheme("/Resources/Themes/LightTheme.xaml");
                    break;
                case "Dark":
                    ApplyTheme("/Resources/Themes/DarkTheme.xaml");
                    break;
            }
        }
        private void ApplyTheme(string resourcePath)
        {
            var app = Application.Current;

            var existing = app.Resources.MergedDictionaries
                .Where(d => d.Source != null && d.Source.OriginalString.Contains("/Resources/Themes/"))
                .ToList();

            foreach (var dict in existing)
                app.Resources.MergedDictionaries.Remove(dict);

            if (!string.IsNullOrEmpty(resourcePath))
            {
                var newTheme = new ResourceDictionary
                {
                    Source = new Uri(resourcePath, UriKind.Relative)
                };
                app.Resources.MergedDictionaries.Add(newTheme);
            }
        }

        private void LanguageButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            button.ContextMenu.IsEnabled = true;
            button.ContextMenu.PlacementTarget = button;
            button.ContextMenu.Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom;
            button.ContextMenu.IsOpen = true;
        }

        private void LanguageMenuItem_Click(object sender, RoutedEventArgs e)
        {
            var menuItem = (MenuItem)sender;
            string languageCode = menuItem.Tag.ToString();
            LanguageHelper.SwitchLanguage(languageCode);

            LanguageButton.Content = languageCode == "ru-RU" ? "Русский" : "English";
        }
    }
}