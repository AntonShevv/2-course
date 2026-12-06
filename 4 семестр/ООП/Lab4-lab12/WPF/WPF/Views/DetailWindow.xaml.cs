using Microsoft.Web.WebView2.Core;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Windows;
using WPF.Models;
using WPF.Resources.Cursors;
using WPF.ViewModels;

namespace WPF
{
    public partial class DetailWindow : Window
    {
        private readonly MainViewModel _mainViewModel;
        private bool _isWebViewInitialized = false;
        private DetailViewModel _viewModel;

        public double SelectedLatitude { get; private set; }
        public double SelectedLongitude { get; private set; }

        public DetailWindow(Service selectedProduct, MainViewModel mainViewModel)
        {
            InitializeComponent();
            this.Cursor = CursorSet.SetCursor();
            _mainViewModel = mainViewModel;
            _viewModel = new DetailViewModel(selectedProduct, mainViewModel);
            this.DataContext = _viewModel;

            _viewModel.PropertyChanged += ViewModel_PropertyChanged;

            InitializeWebView2();
        }

        private void ViewModel_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(DetailViewModel.Address))
            {
                AddressTextBox.Text = _viewModel.Address;
            }
        }

        private async void MapBrowser_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!_isWebViewInitialized)
                {
                    await MapBrowser.EnsureCoreWebView2Async(null);

                    MapBrowser.CoreWebView2.Settings.AreDefaultScriptDialogsEnabled = true;
                    MapBrowser.CoreWebView2.Settings.IsWebMessageEnabled = true;

                    MapBrowser.CoreWebView2.WebMessageReceived += WebView_WebMessageReceived;

                    _isWebViewInitialized = true;
                }

                string mapPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Map", "map.html");
                MapBrowser.Source = new Uri(mapPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации карты: {ex.Message}");
            }
        }

        private void WebView_WebMessageReceived(object sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            try
            {
                var message = e.TryGetWebMessageAsString();
                dynamic data = JsonConvert.DeserializeObject(message);

                if (data.type == "address")
                {
                    Dispatcher.Invoke(() => {
                        _viewModel.Address = data.address;
                        AddressTextBox.Text = data.address;
                        SelectedLatitude = data.latitude;
                        SelectedLongitude = data.longitude;
                    });
                }
            }
            catch (Exception ex)
            {
                Dispatcher.Invoke(() =>
                    MessageBox.Show($"Ошибка обработки адреса: {ex.Message}"));
            }
        }

        private async void InitializeWebView2()
        {
            try
            {
                var env = await CoreWebView2Environment.CreateAsync(
                    userDataFolder: Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                        "YourAppName", "WebView2Data"));

                await MapBrowser.EnsureCoreWebView2Async(env);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации WebView2: {ex.Message}");
            }
        }
        private void LogEvent(string message)
        {
            string logDirectory = @"C:\Users\Антон Шевчик\Documents\2 курс\4 семестр\ООП\Lab4-lab12\WPF\WPF\bin\Release\net8.0-windows";
            string logFilePath = Path.Combine(logDirectory, "event_log.txt");

            if (!Directory.Exists(logDirectory))
            {
                Directory.CreateDirectory(logDirectory);
            }

            if (!File.Exists(logFilePath))
            {
                using (File.Create(logFilePath)) { }
            }

            File.AppendAllText(logFilePath, $"{DateTime.Now:G}: {message}{Environment.NewLine}");
        }


        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LogEvent("Окно DetailWindow было загружено.");
        }


    }
}