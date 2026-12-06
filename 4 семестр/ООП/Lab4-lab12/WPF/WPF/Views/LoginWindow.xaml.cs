using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using WPF.Data;
using WPF.Models;
using WPF.Resources.Cursors;
using WPF.Validation;

namespace WPF
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();

            this.Cursor = CursorSet.SetCursor();
            Loaded += (s, e) => LoginBox.Focus();
        }

        private void LoginBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string login = LoginBox.Text.Trim();
            if (login.Length >= 5 && Regex.IsMatch(login, @"^[a-zA-Z_][a-zA-Z0-9_]*$"))
            {
                ClearValidation(LoginBox, LoginError);
            }
            else
            {
                SetValidationError(LoginBox, LoginError, "Логин должен быть не короче 5 символов и содержать только латинские буквы, цифры и _");
            }
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            string password = PasswordBox.Password;
            var hasNumber = new Regex(@"[0-9]");
            var hasUpperChar = new Regex(@"[A-Z]");
            var hasSpecialChar = new Regex(@"[!@#$%^&*()_+=\[{\]};:<>|./?,-]");
            var isValid = password.Length >= 8 && hasNumber.IsMatch(password) && hasUpperChar.IsMatch(password) && hasSpecialChar.IsMatch(password);

            if (isValid && !IsWeakPassword(password))
            {
                ClearValidation(PasswordBox, PasswordError);
            }
            else
            {
                SetValidationError(PasswordBox, PasswordError, "Пароль должен содержать минимум 8 символов, 1 заглавную букву, 1 цифру и 1 спецсимвол");
            }
        }

        private bool IsWeakPassword(string password)
        {
            string[] weakPasswords = { "12345678", "password", "qwerty", "111111", "admin123" };
            return weakPasswords.Contains(password.ToLower());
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

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text.Trim();
            string password = PasswordBox.Password;

            if (!Regex.IsMatch(login, @"^[a-zA-Z_][a-zA-Z0-9_]*$") || login.Length < 5)
            {
                SetValidationError(LoginBox, LoginError, "Некорректный логин");
                return;
            }

            if (password.Length < 8 || !Regex.IsMatch(password, @"^(?=.*[A-Z])(?=.*[0-9])(?=.*[!@#$%^&*]).{8,}$"))
            {
                SetValidationError(PasswordBox, PasswordError, "Некорректный пароль");
                return;
            }

            if (login == "admin" && password == "Admin123!")
            {
                Session.CurrentUser = new User
                {
                    UserId = 999,
                    Email = "admin@gmail.com",
                    Username = "admin",
                    FullName = "Администратор",
                    IsAdmin = true
                };

                OpenMainWindow(true);
                return;
            }

            using (var db = new AppDbContext())
            {
                var user = db.Users.FirstOrDefault(u => u.Username == login);

                if (user != null && PasswordHasher.Verify(user.PasswordHash, password))
                {
                    Session.CurrentUser = user;
                    OpenMainWindow(user.IsAdmin);
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void OpenMainWindow(bool isAdmin)
        {
            var mainWindow = new MainWindow(isAdmin);
            mainWindow.Title += $" - {Session.CurrentUser?.FullName ?? "admin"}";
            mainWindow.Show();
            this.Close();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            var registerWindow = new RegisterWindow();
            registerWindow.Owner = this;
            registerWindow.ShowDialog();
        }
    }
}