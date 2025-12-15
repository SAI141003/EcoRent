using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcoRent.Data;
using EcoRent.Models;
using System.ComponentModel.DataAnnotations;
using EcoRent.Services;

namespace EcoRent.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _db;
        private readonly IEmailService _emailService;

        public ProfileController(UserManager<ApplicationUser> userManager, ApplicationDbContext db, IEmailService emailService)
        {
            _userManager = userManager;
            _db = db;
            _emailService = emailService;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            var model = new ProfileViewModel
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                ProfilePictureUrl = user.ProfilePictureUrl,
                RegistrationDate = user.RegistrationDate
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.PhoneNumber = model.PhoneNumber;

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                TempData["Message"] = "Profile updated successfully!";
                return RedirectToAction("Index");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View("Index", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadProfilePicture(IFormFile profilePicture)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            if (profilePicture != null && profilePicture.Length > 0)
            {
                // Validate file type
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var extension = Path.GetExtension(profilePicture.FileName).ToLower();
                if (!allowedExtensions.Contains(extension))
                {
                    TempData["Error"] = "Only image files (.jpg, .png, .gif) are allowed.";
                    return RedirectToAction("Index");
                }

                // Validate file size (max 5MB)
                if (profilePicture.Length > 5 * 1024 * 1024)
                {
                    TempData["Error"] = "File size must be less than 5MB.";
                    return RedirectToAction("Index");
                }

                // Generate unique filename
                var fileName = $"{user.Id}_profile{extension}";
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "profiles", fileName);

                // Ensure directory exists
                var directory = Path.GetDirectoryName(filePath);
                if (directory != null)
                {
                    Directory.CreateDirectory(directory);
                }

                // Save file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await profilePicture.CopyToAsync(stream);
                }

                // Update user profile picture URL
                user.ProfilePictureUrl = $"/images/profiles/{fileName}";
                await _userManager.UpdateAsync(user);

                TempData["Message"] = "Profile picture updated successfully!";
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Bookings()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            var now = DateTime.UtcNow;

            var bookings = await _db.Bookings
                .Where(b => b.UserId == user.Id)
                .Include(b => b.Vehicle)
                .OrderByDescending(b => b.StartDate)
                .ToListAsync();

            var model = new BookingsViewModel
            {
                UpcomingBookings = bookings.Where(b => b.StartDate > now && b.Status != "Cancelled").ToList(),
                PastBookings = bookings.Where(b => b.EndDate < now || b.Status == "Cancelled").ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelBooking(int bookingId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            var booking = await _db.Bookings
                .FirstOrDefaultAsync(b => b.BookingID == bookingId && b.UserId == user.Id);

            if (booking == null)
            {
                TempData["Error"] = "Booking not found.";
                return RedirectToAction("Bookings");
            }

            if (booking.Status == "Cancelled")
            {
                TempData["Error"] = "Booking is already cancelled.";
                return RedirectToAction("Bookings");
            }

            // Check if cancellation is allowed (e.g., at least 24 hours before start)
            var timeUntilStart = booking.StartDate - DateTime.UtcNow;
            if (timeUntilStart.TotalHours < 24)
            {
                TempData["Error"] = "Bookings can only be cancelled at least 24 hours before the start date.";
                return RedirectToAction("Bookings");
            }

            // Mark as cancelled
            booking.Status = "Cancelled";
            booking.UpdatedAt = DateTime.UtcNow;

            // Award back points? Maybe not, as a penalty for cancellation
            // Or partial refund logic could be added here

            await _db.SaveChangesAsync();

            // Send cancellation email
            try
            {
                if (!string.IsNullOrEmpty(user.Email))
                {
                    var vehicle = await _db.Vehicles.FindAsync(booking.VehicleID);
                    var emailSubject = "Booking Cancellation Confirmation - EcoRent";
                    var emailBody = $@"
                        <h2>Booking Cancelled</h2>
                        <p>Dear {user.FirstName} {user.LastName},</p>
                        <p>Your booking has been successfully cancelled. Here are the details:</p>
                        <ul>
                            <li><strong>Vehicle:</strong> {vehicle?.Name ?? "Unknown"}</li>
                            <li><strong>Start Date:</strong> {booking.StartDate:MMM dd, yyyy}</li>
                            <li><strong>End Date:</strong> {booking.EndDate:MMM dd, yyyy}</li>
                            <li><strong>Booking ID:</strong> {booking.BookingID}</li>
                        </ul>
                        <p>If you cancelled this booking more than 24 hours before the start date, any payments will be refunded according to our policy.</p>
                        <p>We hope to serve you again in the future for your sustainable transportation needs.</p>
                        <p>Best regards,<br>EcoRent Team</p>
                    ";

                    await _emailService.SendEmailAsync(user.Email, emailSubject, emailBody);
                }
            }
            catch (Exception ex)
            {
                // Log email error but don't fail the cancellation
                Console.WriteLine($"Email sending failed: {ex.Message}");
            }

            TempData["Message"] = "Booking cancelled successfully.";
            return RedirectToAction("Bookings");
        }
    }

    public class ProfileViewModel
    {
        [Display(Name = "First Name")]
        public string? FirstName { get; set; }

        [Display(Name = "Last Name")]
        public string? LastName { get; set; }

        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        [Phone]
        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }

        public string? ProfilePictureUrl { get; set; }

        [Display(Name = "Registration Date")]
        public DateTime RegistrationDate { get; set; }
    }

    public class BookingsViewModel
    {
        public List<Booking> UpcomingBookings { get; set; } = new();
        public List<Booking> PastBookings { get; set; } = new();
    }
}
