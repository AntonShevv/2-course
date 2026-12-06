using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;

namespace WPF.Models
{
    public class Review : INotifyPropertyChanged
    {
        private bool _isEditing;
        private string _comment;
        private int _rating;

        [Key]
        public int ReviewId { get; set; }

        [Required]
        public int UserId { get; set; }

        public User User { get; set; }

        [Required]
        public int ServiceId { get; set; }

        public Service Service { get; set; }

        [Required(ErrorMessage = "Комментарий обязателен")]
        public string Comment
        {
            get => _comment;
            set
            {
                if (_comment != value)
                {
                    _comment = value;
                    OnPropertyChanged();
                }
            }
        }

        [Required]
        [Range(1, 5, ErrorMessage = "Рейтинг должен быть от 1 до 5")]
        public int Rating
        {
            get => _rating;
            set
            {
                if (_rating != value)
                {
                    _rating = value;
                    OnPropertyChanged();
                }
            }
        }

        [Required]
        public DateTime ReviewDate { get; set; } = DateTime.Now;

        public bool IsBlocked { get; set; }

        [NotMapped]
        public bool IsEditing
        {
            get => _isEditing;
            set
            {
                if (_isEditing != value)
                {
                    _isEditing = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void StartEdit()
        {
            IsEditing = true;
        }

        public void CancelEdit(string originalComment, int originalRating)
        {
            Comment = originalComment;
            Rating = originalRating;
            IsEditing = false;
        }
    }
}