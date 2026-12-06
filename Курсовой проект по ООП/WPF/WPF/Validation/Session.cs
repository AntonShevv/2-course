using WPF.Models;

namespace WPF.Validation
{
    public static class Session
    {
        private static User _currentUser;

        public static User CurrentUser
        {
            get => _currentUser;
            set
            {
                if (value == null)
                    throw new ArgumentNullException(nameof(value));

                _currentUser = value;
            }
        }
    }
}