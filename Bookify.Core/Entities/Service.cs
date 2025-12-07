using System.ComponentModel.DataAnnotations;

namespace Bookify.Core.Entities
{
    public class Service
    {
        [Key]
        public int ServiceId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        [MaxLength(500)]
        public string? ImageUrl { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? Price { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}

