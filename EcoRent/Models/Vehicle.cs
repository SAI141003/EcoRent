using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcoRent.Models
{
    public class Vehicle
    {
        [Key]
        public int VehicleID { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string? Make { get; set; }
        public string? Model { get; set; }
        public int Year { get; set; }
        public string? FuelType { get; set; }
        public decimal DailyRate { get; set; }
        public string? EcoRating { get; set; }
        public string? Status { get; set; }

        public string? CreatedByUserId { get; set; }
        public string? ModifiedByUserId { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Navigation
        public ApplicationUser? CreatedByUser { get; set; }
        public ApplicationUser? ModifiedByUser { get; set; }
        public ICollection<Booking>? Bookings { get; set; }
    }
}
