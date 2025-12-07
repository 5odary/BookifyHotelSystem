using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookify.Core.Entities
{
    public class RoomType
    {
        [Key]
        public int RoomTypeId { get; set; }

        [Required, MaxLength(50)]
        public string RName { get; set; } 

        [MaxLength(250)]
        public string Description { get; set; } 

        [Required, Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        public virtual ICollection<Room> Rooms { get; set; } = new List<Room>();
    }

}
