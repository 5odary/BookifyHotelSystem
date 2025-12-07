using System.ComponentModel.DataAnnotations;

namespace Bookify.Core.Entities
{
    public class ContactMessage
    {
        [Key]
        public int MessageId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Required, MaxLength(100)]
        [EmailAddress]
        public string Email { get; set; }

        [Required, MaxLength(1000)]
        public string Message { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;

        public bool IsRead { get; set; } = false;
    }
}

