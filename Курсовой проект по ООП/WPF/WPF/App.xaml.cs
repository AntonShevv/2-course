using System.Configuration;
using System.Data;
using System.Globalization;
using System.Windows;
using WPF.Resources.Languages;

namespace WPF;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private void Application_Startup(object sender, StartupEventArgs e)
    {
        string defaultLanguage = CultureInfo.CurrentUICulture.Name == "ru-RU" ? "ru-RU" : "en-US";
        LanguageHelper.SwitchLanguage(defaultLanguage);

        new LoginWindow().Show();

    }
}

