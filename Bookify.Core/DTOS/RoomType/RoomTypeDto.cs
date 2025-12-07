using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookify.Core.DTOs
{
    
        public class RoomTypeDto
        {
            public int RoomTypeId { get; set; }
            public string RName { get; set; }
            public string? Description { get; set; }
            public decimal Price { get; set; }
       }
    

}
