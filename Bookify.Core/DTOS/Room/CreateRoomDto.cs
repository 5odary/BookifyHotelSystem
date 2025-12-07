using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookify.Core.DTOs.Room
{
    
        public class CreateRoomDto
        {
            public string RoomNumber { get; set; }
            public int FloorNumber { get; set; }
            public int RoomTypeId { get; set; }
        }
    

}
