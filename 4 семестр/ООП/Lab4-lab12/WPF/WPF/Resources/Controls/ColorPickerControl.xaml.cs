using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WPF.Resources.Controls
{
    public partial class ColorPickerControl : UserControl
    {
        public ColorPickerControl()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty SelectedColorProperty =
            DependencyProperty.Register(
                "SelectedColor",
                typeof(Color),
                typeof(ColorPickerControl),
                new FrameworkPropertyMetadata(Colors.Black, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, null, CoerceSelectedColor),
                ValidateSelectedColor);

        public Color SelectedColor
        {
            get => (Color)GetValue(SelectedColorProperty);
            set => SetValue(SelectedColorProperty, value);
        }

        private static bool ValidateSelectedColor(object value) =>
            value is Color c && (c != Colors.Transparent);

        private static object CoerceSelectedColor(DependencyObject d, object baseValue)
        {
            var color = (Color)baseValue;
            if (color == Colors.Transparent)
                return Colors.Black;
            return color;
        }

        private void ColorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ColorComboBox.SelectedItem is ComboBoxItem item)
            {
                switch (item.Content.ToString())
                {
                    case "Красный":
                        SelectedColor = Colors.Red; break;
                    case "Зелёный":
                        SelectedColor = Colors.Green; break;
                    case "Синий":
                        SelectedColor = Colors.Blue; break;
                }
            }
        }
    }
}
