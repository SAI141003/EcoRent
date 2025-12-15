using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcoRent.Data;
using EcoRent.Models;
using EcoRent.Services;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;

namespace EcoRent.Controllers
{
    [Authorize(Roles = "Customer")]
    public class CustomerController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailService _emailService;

        public CustomerController(ApplicationDbContext db, UserManager<ApplicationUser> userManager, IEmailService emailService)
        {
            _db = db;
            _userManager = userManager;
            _emailService = emailService;
        }

        public async Task<IActionResult> Dashboard()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var user = await _userManager.FindByIdAsync(userId);

            var dashboard = new CustomerDashboardViewModel
            {
                User = user,
                ActiveBookings = await _db.Bookings
                    .Include(b => b.Vehicle)
                    .Where(b => b.UserId == userId && b.Status == "Approved" &&
                               b.StartDate <= DateTime.Today && b.EndDate >= DateTime.Today)
                    .ToListAsync(),
                UpcomingBookings = await _db.Bookings
                    .Include(b => b.Vehicle)
                    .Where(b => b.UserId == userId && b.Status == "Approved" &&
                               b.StartDate > DateTime.Today)
                    .OrderBy(b => b.StartDate)
                    .ToListAsync(),
                BookingHistory = await _db.Bookings
                    .Include(b => b.Vehicle)
                    .Where(b => b.UserId == userId && b.EndDate < DateTime.Today)
                    .OrderByDescending(b => b.EndDate)
                    .Take(5)
                    .ToListAsync()
            };

            return View(dashboard);
        }

        public async Task<IActionResult> BrowseVehicles(string? search, string? fuelType, DateTime? startDate, DateTime? endDate)
        {
            var query = _db.Vehicles
                .Where(v => v.Status == "Available")
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(v => (v.Make ?? "").Contains(search) ||
                                        (v.Model ?? "").Contains(search) ||
                                        (v.Name ?? "").Contains(search));
            }

            if (!string.IsNullOrEmpty(fuelType))
            {
                query = query.Where(v => v.FuelType == fuelType);
            }

            // Check availability for selected dates
            if (startDate.HasValue && endDate.HasValue)
            {
                var conflictingBookings = _db.Bookings
                    .Where(b => b.Status == "Approved" &&
                               ((b.StartDate <= endDate && b.EndDate >= startDate)))
                    .Select(b => b.VehicleID);

                query = query.Where(v => !conflictingBookings.Contains(v.VehicleID));
            }

            var vehicles = await query.ToListAsync();

            ViewBag.Search = search;
            ViewBag.FuelType = fuelType;
            ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");

            return View(vehicles);
        }

        public async Task<IActionResult> BookVehicle(int vehicleId, DateTime? startDate, DateTime? endDate)
        {
            var vehicle = await _db.Vehicles.FindAsync(vehicleId);
            if (vehicle == null || vehicle.Status != "Available")
            {
                TempData["Error"] = "Vehicle not found or not available.";
                return RedirectToAction("BrowseVehicles");
            }

            var availableExtras = await _db.Extras
                .Where(e => e.IsActive)
                .ToListAsync();

            var model = new BookingViewModel
            {
                Vehicle = vehicle,
                AvailableExtras = availableExtras,
                StartDate = startDate ?? DateTime.Today.AddDays(1),
                EndDate = endDate ?? DateTime.Today.AddDays(3)
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateBooking(BookingViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // Re-populate the view model
                model.Vehicle = await _db.Vehicles.FindAsync(model.VehicleID);
                model.AvailableExtras = await _db.Extras.Where(e => e.IsActive).ToListAsync();
                return View("BookVehicle", model);
            }

            // Validate dates
            if (model.StartDate >= model.EndDate)
            {
                ModelState.AddModelError("", "End date must be after start date.");
                model.Vehicle = await _db.Vehicles.FindAsync(model.VehicleID);
                model.AvailableExtras = await _db.Extras.Where(e => e.IsActive).ToListAsync();
                return View("BookVehicle", model);
            }

            if (model.StartDate < DateTime.Today)
            {
                ModelState.AddModelError("", "Start date cannot be in the past.");
                model.Vehicle = await _db.Vehicles.FindAsync(model.VehicleID);
                model.AvailableExtras = await _db.Extras.Where(e => e.IsActive).ToListAsync();
                return View("BookVehicle", model);
            }

            // Check vehicle availability
            var conflictingBooking = await _db.Bookings
                .AnyAsync(b => b.VehicleID == model.VehicleID &&
                              b.Status == "Approved" &&
                              ((b.StartDate <= model.EndDate && b.EndDate >= model.StartDate)));

            if (conflictingBooking)
            {
                TempData["Error"] = "Vehicle is not available for the selected dates.";
                return RedirectToAction("BookVehicle", new { vehicleId = model.VehicleID, startDate = model.StartDate, endDate = model.EndDate });
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                TempData["Error"] = "User not authenticated.";
                return RedirectToAction("Login", "Account");
            }

            var vehicle = await _db.Vehicles.FindAsync(model.VehicleID);
            if (vehicle == null)
            {
                TempData["Error"] = "Vehicle not found.";
                return RedirectToAction("BrowseVehicles");
            }

            // Calculate total amount
            var days = (model.EndDate - model.StartDate).Days;
            decimal totalAmount = vehicle.DailyRate * days;

            // Add selected extras
            var selectedExtras = new List<BookingExtra>();
            if (model.SelectedExtraIds != null)
            {
                foreach (var extraId in model.SelectedExtraIds)
                {
                    var extra = await _db.Extras.FindAsync(extraId);
                    if (extra != null)
                    {
                        totalAmount += extra.PricePerDay * days;
                        selectedExtras.Add(new BookingExtra
                        {
                            ExtraID = extraId,
                            Quantity = 1 // Default to 1, could be made configurable
                        });
                    }
                }
            }

            // Create booking
            var booking = new Booking
            {
                UserId = userId,
                VehicleID = model.VehicleID,
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                TotalAmount = totalAmount,
                Status = "Pending", // Requires admin approval
                CreatedAt = DateTime.UtcNow
            };

            _db.Bookings.Add(booking);
            await _db.SaveChangesAsync();

            // Add booking extras
            foreach (var bookingExtra in selectedExtras)
            {
                bookingExtra.BookingID = booking.BookingID;
                _db.BookingExtras.Add(bookingExtra);
            }
            await _db.SaveChangesAsync();

            // Send confirmation email
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null && !string.IsNullOrEmpty(user.Email))
            {
                try
                {
                    var emailSubject = "Booking Request Submitted - EcoRent";
                    var emailBody = $@"
                        <h2>Booking Request Submitted</h2>
                        <p>Dear {user.FirstName} {user.LastName},</p>
                        <p>Your booking request has been submitted and is pending admin approval.</p>
                        <p><strong>Booking Details:</strong></p>
                        <ul>
                            <li>Vehicle: {vehicle?.Name}</li>
                            <li>Start Date: {model.StartDate:MMM dd, yyyy}</li>
                            <li>End Date: {model.EndDate:MMM dd, yyyy}</li>
                            <li>Duration: {days} days</li>
                            <li>Total Amount: ${totalAmount:F2}</li>
                        </ul>
                        <p>You will receive an email once your booking is approved. Thank you for choosing EcoRent!</p>
                        <p>Best regards,<br>EcoRent Team</p>
                    ";

                    await _emailService.SendEmailAsync(user.Email, emailSubject, emailBody);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Email sending failed: {ex.Message}");
                }
            }

            TempData["Message"] = "Booking request submitted successfully! You will receive a confirmation email once approved.";
            return RedirectToAction("Dashboard");
        }

        public async Task<IActionResult> BookingDetails(int bookingId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var booking = await _db.Bookings
                .Include(b => b.Vehicle)
                .Include(b => b.BookingExtras!)
                .ThenInclude(be => be.Extra)
                .FirstOrDefaultAsync(b => b.BookingID == bookingId && b.UserId == userId);

            if (booking == null)
            {
                TempData["Error"] = "Booking not found.";
                return RedirectToAction("Dashboard");
            }

            return View(booking);
        }
    }

    public class CustomerDashboardViewModel
    {
        public ApplicationUser? User { get; set; }
        public List<Booking> ActiveBookings { get; set; } = new();
        public List<Booking> UpcomingBookings { get; set; } = new();
        public List<Booking> BookingHistory { get; set; } = new();
    }

    public class BookingViewModel
    {
        public int VehicleID { get; set; }
        public Vehicle? Vehicle { get; set; }
        public List<Extra> AvailableExtras { get; set; } = new();
        public int[]? SelectedExtraIds { get; set; }

        [Required]
        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required]
        [Display(Name = "End Date")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }
    }
}
