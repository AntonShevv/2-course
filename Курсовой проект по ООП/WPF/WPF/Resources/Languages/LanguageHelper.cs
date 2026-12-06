using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace WPF.Resources.Languages
{
    public static class LanguageHelper
    {
        public static void SwitchLanguage(string languageCode)
        {
            var dict = new ResourceDictionary();
            dict.Source = new Uri($"/Resources/Languages/lang.{languageCode}.xaml", UriKind.Relative);

            var oldDict = Application.Current.Resources.MergedDictionaries
                .FirstOrDefault(d => d.Source != null && d.Source.ToString().Contains("lang."));

            if (oldDict != null)
                Application.Current.Resources.MergedDictionaries.Remove(oldDict);

            Application.Current.Resources.MergedDictionaries.Add(dict);
        }
    }
}
