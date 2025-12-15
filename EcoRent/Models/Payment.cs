using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcoRent.Models
{
    public class Payment
    {
        [Key]
        public int PaymentID { get; set; }

        [ForeignKey("Booking")]
        public int BookingID { get; set; }

        [Required]
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        [Required]
        public decimal Amount { get; set; }

        public string Method { get; set; } = "Credit Card"; // Credit Card, Debit Card, PayPal, etc.
        public string Status { get; set; } = "Completed"; // Pending, Completed, Failed, Refunded
        public string? TransactionRef { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public Booking? Booking { get; set; }
    }
}
