using System.ComponentModel.DataAnnotations;

namespace Bookify.Core.DTOs.Auth
{
     public class UpdateUserDto
        {
            [Required(ErrorMessage = "Name is required")]
            [StringLength(50, ErrorMessage = "Name cannot exceed 50 characters")]
            public string Name { get; set; }

            [Required(ErrorMessage = "Email is required")]
            [EmailAddress(ErrorMessage = "Invalid Email Address")]
            [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
            public string Email { get; set; }

            [Phone(ErrorMessage = "Invalid phone number")]
            [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters")]
            public string? PhoneNumber { get; set; }


            [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be between 6 and 100 characters")]
                public string Password { get; set; }
        }
    

}
