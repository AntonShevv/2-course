using System.Globalization;
using System.Windows.Data;
namespace WPF.Converters
{
    public class RatingToCommentConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int rating)
            {
                return rating switch
                {
                    >= 4 => "Положительный отзыв",
                    3 => "Нейтральный отзыв",
                    _ => "Негативный отзыв"
                };
            }
            return "";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotImplementedException();
    }
}
