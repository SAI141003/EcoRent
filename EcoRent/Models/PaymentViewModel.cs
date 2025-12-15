using System.ComponentModel.DataAnnotations;

namespace EcoRent.Models
{
    public class PaymentViewModel
    {
        public int BookingID { get; set; }
        public Booking? Booking { get; set; }
        public decimal Amount { get; set; }

        [Required]
        [Display(Name = "Payment Method")]
        public string PaymentMethod { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Card Number")]
        [StringLength(19, MinimumLength = 13)]
        public string CardNumber { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Expiry Date (MM/YY)")]
        [RegularExpression(@"^(0[1-9]|1[0-2])\/\d{2}$", ErrorMessage = "Expiry date must be in MM/YY format")]
        public string ExpiryDate { get; set; } = string.Empty;

        [Required]
        [Display(Name = "CVV")]
        [StringLength(4, MinimumLength = 3)]
        public string CVV { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Cardholder Name")]
        public string CardholderName { get; set; } = string.Empty;

        [Display(Name = "Billing Address (if different from profile)")]
        public string? BillingAddress { get; set; }
    }
}
