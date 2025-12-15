using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcoRent.Models
{
    public class BookingExtra
    {
        [Key]
        public int BookingExtraID { get; set; }

        [Required]
        [ForeignKey("Booking")]
        public int BookingID { get; set; }

        [Required]
        [ForeignKey("Extra")]
        public int ExtraID { get; set; }

        public int Quantity { get; set; } = 1;
        public decimal PricePerDay { get; set; }
        public decimal LineTotal { get; set; }

        // Navigation
        public Booking? Booking { get; set; }
        public Extra? Extra { get; set; }
    }
}
