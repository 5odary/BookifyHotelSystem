using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookify.Core.Entities
{
    public class Room
    {
        [Key]
        public int RoomId { get; set; }

        [Required, MaxLength(20)]
        public string RoomNumber { get; set; } 

        [Required]
        public int FloorNumber { get; set; }

        public bool IsAvailable { get; set; } = true;

        [Required]
        public int RoomTypeId { get; set; }

        public virtual RoomType RoomType { get; set; }
        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        [NotMapped]
        public decimal PricePerNight { get; set; }
    }

}
