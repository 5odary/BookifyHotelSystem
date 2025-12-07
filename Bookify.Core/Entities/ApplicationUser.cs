using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Bookify.Core.Entities
{
    public class ApplicationUser : IdentityUser<int>
    {
        [Required, MaxLength(50)]
        public string FirstName { get; set; }

        [Required, MaxLength(50)]
        public string LastName { get; set; }

        [Required, MaxLength(20)]
        public string Role { get; set; } = "User";


        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
