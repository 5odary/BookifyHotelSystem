using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookify.Core.Entities
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;

        [Required, Range(0, double.MaxValue)]
        public decimal Amount { get; set; }

        [Required, MaxLength(20)]
        public string Status { get; set; } = "Pending";

        [MaxLength(100)]
        public string StripeId { get; set; } 

        [Required]
        public int BookingId { get; set; }
        public virtual Booking Booking { get; set; } 
    }

}
