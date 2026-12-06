using System.Windows;
using WPF.Models;
using WPF.Resources.Cursors;
using WPF.ViewModels;

namespace WPF
{
    public partial class ServiceEditWindow : Window
    {
        public Service Service => ((ServiceEditViewModel)DataContext).Service;

        public ServiceEditWindow(Service service)
        {
            InitializeComponent();
            this.Cursor = CursorSet.SetCursor();
            DataContext = new ServiceEditViewModel(service, this);
        }
    }
}