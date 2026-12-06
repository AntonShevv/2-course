using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPF.Models
{
    public class Service
    {
        [Key]
        public int ServiceId { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        [Range(0, 5)]
        public double Rating { get; set; }

        [Required]
        public bool IsAvailable { get; set; }


        [Required]
        public string ImagePath { get; set; }

        [Required]
        public double Price { get; set; }

        [Required]
        public string Duration { get; set; }

        [Required]
        public string Category { get; set; }

        [Range(0, 100)]
        public int DiscountPercent { get; set; }

        public virtual ICollection<Order> Orders { get; set; }
        public virtual ICollection<Review> Reviews { get; set; }

        public double DiscountedPrice => Price * (100 - DiscountPercent) / 100;
    }
}