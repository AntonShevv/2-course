using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace WPF.Models
{
    public class ConsultationRequest : INotifyPropertyChanged
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string ClientName { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public DateTime RequestDate { get; set; } = DateTime.Now;

        [Required]
        public bool IsProcessed { get; set; } = false;

        public string Notes { get; set; }

        [Required]
        public int UserId { get; set; }

        public virtual User User { get; set; }

        private string _adminResponse;
        public string AdminResponse
        {
            get => _adminResponse;
            set
            {
                if (_adminResponse != value)
                {
                    _adminResponse = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(HasAdminResponse)); // Добавляем дополнительное уведомление
                }
            }
        }

        public bool HasAdminResponse => !string.IsNullOrEmpty(AdminResponse);

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}