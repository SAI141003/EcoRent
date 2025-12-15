using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcoRent.Models
{
    public class Booking
    {
        [Key]
        public int BookingID { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty; // Link to Identity user

        [ForeignKey("Vehicle")]
        public int VehicleID { get; set; }

        public string? ApprovedByAdminId { get; set; } // Admin who approved the booking

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, Approved, Active, Completed, Cancelled
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public ApplicationUser? User { get; set; }
        public Vehicle? Vehicle { get; set; }
        public ApplicationUser? ApprovedByAdmin { get; set; }
        public ICollection<Payment>? Payments { get; set; }
        public ICollection<BookingExtra>? BookingExtras { get; set; }
    }
}
