using System.Windows;
using WPF.Models;
using WPF.Resources.Cursors;
using WPF.Validation;
using WPF.ViewModels;

namespace WPF
{
    public partial class ReviewWindow : Window
    {
        public ReviewWindow(ReviewViewModel reviewVM)
        {
            InitializeComponent();
            this.Cursor = CursorSet.SetCursor();
            WindowStartupLocation = WindowStartupLocation.CenterScreen;

            reviewVM.CurrentWindow = this;
            DataContext = reviewVM;

            if (reviewVM.IsEditMode)
            {
                ServiceIdTextBox.IsEnabled = false;
            }

            if (Session.CurrentUser == null)
            {
                MessageBox.Show("Требуется авторизация", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                this.Close();
            }
            else
            {
                reviewVM.CurrentUser = Session.CurrentUser;
            }
        }
    }
}