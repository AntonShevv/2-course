using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPF.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }
        [Required]
        public string ClientName { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string TitleService { get; set; }
        [Required]
        public string Notes { get; set; }
        [Required]
        public string Adress { get; set; }
        [Required]
        public string Status { get; set; } = "Новый";
        [Required]
        public DateTime OrderDate { get; set; }
        [Required]
        public int ServiceId { get; set; }
        public virtual Service Service { get; set; }

        public int? UserId { get; set; }
        public virtual User User { get; set; }
    }


}
