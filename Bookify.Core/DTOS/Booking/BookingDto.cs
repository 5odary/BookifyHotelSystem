using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookify.Core.DTOs.Booking
{
    public class BookingDto
    {
            public int BookingId { get; set; }
            public int RoomId { get; set; }
            public string RoomName { get; set; }
            public int RoomNumber { get; set; }
            public int UserId { get; set; }
            public DateTime CheckIn { get; set; }
            public DateTime CheckOut { get; set; }
            public decimal TotalAmount { get; set; }
            public string Status { get; set; }
        
    }
}
