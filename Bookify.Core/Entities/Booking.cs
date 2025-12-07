using System.ComponentModel.DataAnnotations;


namespace Bookify.Core.Entities
{
    public class Booking
    {
        [Key]
        public int BookingId { get; set; }

        [Required]
        public DateTime CheckInDate { get; set; }

        [Required]
        public DateTime CheckOutDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Required, MaxLength(20)]
        public string Status { get; set; } = "Pending";

        [Required, Range(0, double.MaxValue)]
        public decimal TotalAmount { get; set; }

        [Required]
        public int UserId { get; set; }
        public ApplicationUser User { get; set; } 

        [Required]
        public int RoomId { get; set; }
        public Room Room { get; set; } 

        public virtual Payment Payment { get; set; } 
    }

}
