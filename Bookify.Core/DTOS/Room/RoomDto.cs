using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookify.Core.DTOs.Room
{
    
        public class RoomDto
        {
            public int RoomId { get; set; }
            public string RoomNumber { get; set; }
            public int FloorNumber { get; set; }
            public bool IsAvailable { get; set; }
            public int RoomTypeId { get; set; }
        }
    

}
