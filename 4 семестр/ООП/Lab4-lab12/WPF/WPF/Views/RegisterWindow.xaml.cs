using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Resources;
using System.Text.RegularExpressions;
using WPF.Data;
using WPF.Models;
using WPF.Resources.Cursors;
using WPF.Validation;
using System.Linq;

namespace WPF
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
            this.Cursor = CursorSet.SetCursor();
            Loaded += (s, e) => FullNameTextBox.Focus();
        }

        private bool ValidateAllFields()
        {
            bool isValid = true;

            string name = FullNameTextBox.Text.Trim();
            if (name.Length < 3 || !Regex.IsMatch(name, @"^[а-яА-ЯёЁa-zA-Z\s]+$"))
            {
                SetValidationError(FullNameTextBox, FullNameError, "Имя должно содержать только буквы и быть не короче 3 символов.");
                isValid = false;
            }

            string username = UsernameTextBox.Text.Trim();
            if (username.Length < 5 || !Regex.IsMatch(username, @"^[a-zA-Z_][a-zA-Z0-9_]*$"))
            {
                SetValidationError(UsernameTextBox, UsernameError, "Логин должен быть не короче 5 символов, содержать только латинские буквы, цифры и _, не начинаться с цифры.");
                isValid = false;
            }

            string password = PasswordBox.Password;
            var hasNumber = new Regex(@"[0-9]");
            var hasUpperChar = new Regex(@"[A-Z]");
            var hasSpecialChar = new Regex(@"[!@#$%^&*()_+=\[{\]};:<>|./?,-]");
            var isStrongPassword = password.Length >= 8 && hasNumber.IsMatch(password) && hasUpperChar.IsMatch(password) && hasSpecialChar.IsMatch(password);

            if (!isStrongPassword || IsWeakPassword(password))
            {
                SetValidationError(PasswordBox, PasswordError, "Пароль должен быть не короче 8 символов, содержать 1 заглавную букву, 1 цифру и 1 спецсимвол.");
                isValid = false;
            }

            string email = EmailTextBox.Text.Trim();
            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$") || IsTempEmail(email))
            {
                SetValidationError(EmailTextBox, EmailError, "Введите корректный email");
                isValid = false;
            }

            return isValid;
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
                SetValidationError(FullNameTextBox, FullNameError, "Имя должно содержать только буквы и быть не короче 3 символов.");
            }
        }

        private void UsernameTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string username = UsernameTextBox.Text.Trim();
            if (username.Length >= 5 && Regex.IsMatch(username, @"^[a-zA-Z_][a-zA-Z0-9_]*$"))
            {
                ClearValidation(UsernameTextBox, UsernameError);
            }
            else
            {
                SetValidationError(UsernameTextBox, UsernameError, "Логин должен быть не короче 5 символов, содержать только латинские буквы, цифры и _, не начинаться с цифры.");
            }
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            string password = PasswordBox.Password;
            var hasNumber = new Regex(@"[0-9]");
            var hasUpperChar = new Regex(@"[A-Z]");
            var hasSpecialChar = new Regex(@"[!@#$%^&*()_+=\[{\]};:<>|./?,-]");
            var isStrongPassword = password.Length >= 8 && hasNumber.IsMatch(password) && hasUpperChar.IsMatch(password) && hasSpecialChar.IsMatch(password);

            if (isStrongPassword && !IsWeakPassword(password))
            {
                ClearValidation(PasswordBox, PasswordError);
            }
            else
            {
                SetValidationError(PasswordBox, PasswordError, "Пароль должен быть не короче 8 символов, содержать 1 заглавную букву, 1 цифру и 1 спецсимвол.");
            }
        }

        private bool IsWeakPassword(string password)
        {
            string[] weakPasswords = { "12345678", "password", "qwerty", "111111", "admin123" };
            return weakPasswords.Contains(password.ToLower());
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
        }

        private bool IsTempEmail(string email)
        {
            string[] tempDomains = { "temp-mail", "10minutemail", "guerrillamail", "mailinator" };
            return tempDomains.Any(domain => email.Contains(domain));
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateAllFields())
            {
                MessageBox.Show("Пожалуйста, исправьте ошибки в форме перед регистрацией.",
                    "Ошибки ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var user = new User
            {
                FullName = FullNameTextBox.Text.Trim(),
                Username = UsernameTextBox.Text.Trim(),
                PasswordHash = PasswordHasher.Hash(PasswordBox.Password),
                Email = EmailTextBox.Text.Trim(),
                IsAdmin = false
            };

            var validationErrors = ValidationHelper.ValidateUser(user);
            if (validationErrors.Any())
            {
                MessageBox.Show(string.Join("\n", validationErrors.Select(err => err.ErrorMessage)),
                    "Ошибки валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var db = new AppDbContext())
                {
                    if (db.Users.Any(u => u.Username == user.Username))
                    {
                        MessageBox.Show("Пользователь с таким логином уже существует",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    if (db.Users.Any(u => u.Email == user.Email))
                    {
                        MessageBox.Show("Пользователь с таким email уже существует",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    db.Users.Add(user);
                    db.SaveChanges();
                }

                MessageBox.Show("Регистрация успешно завершена!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                if (Owner is LoginWindow loginWindow)
                {
                    loginWindow.LoginBox.Text = user.Username;
                    loginWindow.PasswordBox.Clear();
                    loginWindow.PasswordBox.Focus();
                }

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка при регистрации: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SetValidationError(Control control, TextBlock errorBlock, string message)
        {
            if (control == null || errorBlock == null) return;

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
            if (control == null || errorBlock == null) return;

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
    }
}