using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WPF.Resources.Controls
{
    public partial class RatingControl : UserControl
    {
        public ObservableCollection<string> Stars { get; set; } = new();

        public RatingControl()
        {
            InitializeComponent();
            UpdateStars();
        }

        public static readonly DependencyProperty RatingProperty =
            DependencyProperty.Register(
                "Rating",
                typeof(int),
                typeof(RatingControl),
                new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnRatingChanged, CoerceRating),
                ValidateRating);

        public static readonly DependencyProperty MaxRatingProperty =
            DependencyProperty.Register(
                "MaxRating",
                typeof(int),
                typeof(RatingControl),
                new PropertyMetadata(5, OnMaxRatingChanged));

        public int Rating
        {
            get => (int)GetValue(RatingProperty);
            set => SetValue(RatingProperty, value);
        }

        public int MaxRating
        {
            get => (int)GetValue(MaxRatingProperty);
            set => SetValue(MaxRatingProperty, value);
        }

        private static bool ValidateRating(object value) => (int)value >= 0;
        private static object CoerceRating(DependencyObject d, object baseValue)
        {
            var ctrl = (RatingControl)d;
            int val = (int)baseValue;
            if (val > ctrl.MaxRating) return ctrl.MaxRating;
            return val;
        }

        private static void OnRatingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var ctrl = (RatingControl)d;
            ctrl.RaiseEvent(new RoutedEventArgs(RatingChangedEvent));
            ctrl.UpdateStars();
        }

        private static void OnMaxRatingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var ctrl = (RatingControl)d;
            ctrl.UpdateStars();
        }

        private void UpdateStars()
        {
            Stars.Clear();
            for (int i = 1; i <= MaxRating; i++)
            {
                Stars.Add(i <= Rating ? "★" : "☆");
            }
        }

        public static readonly RoutedEvent RatingChangedEvent =
            EventManager.RegisterRoutedEvent("RatingChanged", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(RatingControl));
        public static readonly RoutedEvent RatingChangingEvent =
            EventManager.RegisterRoutedEvent("RatingChanging", RoutingStrategy.Tunnel, typeof(RoutedEventHandler), typeof(RatingControl));
        public static readonly RoutedEvent RatingClickedEvent =
            EventManager.RegisterRoutedEvent("RatingClicked", RoutingStrategy.Direct, typeof(RoutedEventHandler), typeof(RatingControl));

        public event RoutedEventHandler RatingChanged
        {
            add => AddHandler(RatingChangedEvent, value);
            remove => RemoveHandler(RatingChangedEvent, value);
        }

        public event RoutedEventHandler RatingChanging
        {
            add => AddHandler(RatingChangingEvent, value);
            remove => RemoveHandler(RatingChangingEvent, value);
        }

        public event RoutedEventHandler RatingClicked
        {
            add => AddHandler(RatingClickedEvent, value);
            remove => RemoveHandler(RatingClickedEvent, value);
        }

        private void Star_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            int index = Stars.IndexOf((string)button.Content) + 1;

            RaiseEvent(new RoutedEventArgs(RatingChangingEvent));
            RaiseEvent(new RoutedEventArgs(RatingClickedEvent));

            Rating = index;
        }

        public static RoutedUICommand SetRatingCommand = new RoutedUICommand("Set Rating", "SetRating", typeof(RatingControl));
    }
}
