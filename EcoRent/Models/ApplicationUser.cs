using Microsoft.AspNetCore.Identity;

namespace EcoRent.Models
{
    public class ApplicationUser : IdentityUser
    {
        // Additional properties can be added here if needed
        // For example, FirstName, LastName, etc.
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;
        public string? ProfilePictureUrl { get; set; }

        // Admin and Customer approval fields
        public bool IsApproved { get; set; } = false; // For customer approval workflow
        public string? DriverLicenseNumber { get; set; }
        public string? Address { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public string? ApprovedByAdminId { get; set; }

        // Navigation properties
        public ApplicationUser? ApprovedByAdmin { get; set; }
        public ICollection<Booking>? Bookings { get; set; }
    }
}
