using Newtonsoft.Json;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Resources;
using System.Windows.Shapes;
using WPF.Data;
using WPF.db.UnitOfWork;
using WPF.Models;
using WPF.Resources.Cursors;
using WPF.Resources.Languages;
using WPF.Validation;
using WPF.ViewModels;

namespace WPF;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly IUnitOfWork _unitOfWork;
    public MainWindow()
    {
        InitializeComponent();
        this.Cursor = CursorSet.SetCursor();
         var viewModel = new MainViewModel();


        if (Session.CurrentUser != null)
        {
            viewModel.CurrentUser = Session.CurrentUser;
            viewModel.OrderVM.CurrentUser = Session.CurrentUser;
            viewModel.OrderVM.LoadOrders();
        }

        DataContext = viewModel; 
    }

    public MainWindow(bool isAdmin) : this()
    {

    }
    
    private void ShowConsultationWindow_Click(object sender, RoutedEventArgs e)
    {
        var currentUser = ((MainViewModel)DataContext).CurrentUser;
        var consultationWindow = new ConsultationWindow
        {
            Owner = this,
            DataContext = new ConsultationViewModel(currentUser),
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };
        consultationWindow.ShowDialog();
    }
    private void ListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        var listView = sender as ListView;

        if (listView?.SelectedItem is Service selectedService)
        {
            var detailWindow = new DetailWindow(selectedService, (MainViewModel)DataContext);
            detailWindow.Owner = this;
            detailWindow.ShowDialog();
        }
    }

}