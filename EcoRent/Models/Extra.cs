using System.ComponentModel.DataAnnotations;

namespace EcoRent.Models
{
    public class Extra
    {
        [Key]
        public int ExtraID { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public decimal PricePerDay { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public ICollection<BookingExtra>? BookingExtras { get; set; }
    }
}
