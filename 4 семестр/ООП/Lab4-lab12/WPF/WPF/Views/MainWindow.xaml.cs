using Newtonsoft.Json;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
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
using WPF.Resources.Controls;
using WPF.Resources.Cursors;
using WPF.Resources.Languages;
using WPF.Validation;
using WPF.ViewModels;

namespace WPF
{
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

            if (!DatabaseHelper.DatabaseExists())
            {
                MessageBox.Show("БД не найдена. Создаю...");
                try
                {
                    DatabaseHelper.RunCreateScripts();
                    MessageBox.Show("База данных успешно создана.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при создании БД: " + ex.Message);
                    Close();
                    return;
                }
            }

            var viewModel = new MainViewModel();

            if (Session.CurrentUser != null)
            {
                viewModel.CurrentUser = Session.CurrentUser;
                viewModel.OrderVM.CurrentUser = Session.CurrentUser;
                viewModel.OrderVM.LoadOrders();
            }

            CommandBindings.Add(new CommandBinding(
                RatingControl.SetRatingCommand,
                SetRatingCommandExecuted,
                SetRatingCommandCanExecute));

            DataContext = viewModel;
        }

        public MainWindow(bool isAdmin) : this()
        {
            // Здесь можно добавить логику для админа, если нужна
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
            if (sender is ListView listView && listView.SelectedItem is Service selectedService)
            {
                var detailWindow = new DetailWindow(selectedService, (MainViewModel)DataContext)
                {
                    Owner = this
                };
                detailWindow.ShowDialog();
            }
        }

        private void SetRatingCommandExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (e.Parameter is string param && int.TryParse(param, out int value))
            {
                rating.Rating = value;
            }
        }

        private void SetRatingCommandCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
        }

        private void RatingControl_RatingChanged(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("RatingChanged (Bubbling)");
        }

        private void RatingControl_RatingChanging(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("RatingChanging (Tunneling)");
        }

        private void RatingControl_RatingClicked(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("RatingClicked (Direct)");
        }

        /*
        private void LoadServices()
        {
            using var connection = new SqlConnection(DatabaseHelper.ConnectionString);
            var adapter = new SqlDataAdapter("SELECT * FROM Services", connection);
            var table = new DataTable();
            adapter.Fill(table);
            ServicesDataGrid.ItemsSource = table.DefaultView;
        }

        private void AddService(string title, string description, decimal price)
        {
            using var connection = new SqlConnection(DatabaseHelper.ConnectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();
            try
            {
                var command = new SqlCommand("INSERT INTO Services (Title, Description, Price) VALUES (@Title, @Desc, @Price)", connection, transaction);
                command.Parameters.AddWithValue("@Title", title);
                command.Parameters.AddWithValue("@Desc", description);
                command.Parameters.AddWithValue("@Price", price);
                command.ExecuteNonQuery();
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        private void RunStoredProcExample(string category)
        {
            using var connection = new SqlConnection(DatabaseHelper.ConnectionString);
            var command = new SqlCommand("GetServicesByCategory", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.AddWithValue("@Category", category);
            var adapter = new SqlDataAdapter(command);
            var table = new DataTable();
            adapter.Fill(table);
            ServicesDataGrid.ItemsSource = table.DefaultView;
        }
        */
    }
}
