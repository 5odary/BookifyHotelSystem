using System.ComponentModel.DataAnnotations;

namespace Bookify.Core.Entities
{
    public class Cart
    {
        [Key]
        public int CartId { get; set; }

        [Required]
        public int UserId { get; set; }
        public virtual ApplicationUser User { get; set; }

        [Required]
        public int RoomId { get; set; }
        public virtual Room Room { get; set; }

        public DateTime DateAdded { get; set; } = DateTime.Now;

        public DateTime? CheckInDate { get; set; }
        public DateTime? CheckOutDate { get; set; }
    }
}

