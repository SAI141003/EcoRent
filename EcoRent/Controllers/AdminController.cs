using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcoRent.Data;
using EcoRent.Models;
using EcoRent.Services;
using System.ComponentModel.DataAnnotations;

namespace EcoRent.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailService _emailService;

        public AdminController(ApplicationDbContext db, UserManager<ApplicationUser> userManager, IEmailService emailService)
        {
            _db = db;
            _userManager = userManager;
            _emailService = emailService;
        }

        public IActionResult Index()
        {
            var dashboard = new AdminDashboardViewModel
            {
                TotalVehicles = _db.Vehicles.Count(),
                TotalBookings = _db.Bookings.Count(),
                TotalUsers = _userManager.Users.Count(),
                PendingApprovals = _userManager.Users.Count(u => !u.IsApproved),
                TotalExtras = _db.Extras.Count(),
                RecentBookings = _db.Bookings
                    .Include(b => b.User)
                    .Include(b => b.Vehicle)
                    .OrderByDescending(b => b.CreatedAt)
                    .Take(5)
                    .ToList()
            };

            return View(dashboard);
        }

        public async Task<IActionResult> PendingApprovals()
        {
            var pendingUsers = await _userManager.Users
                .Where(u => !u.IsApproved)
                .OrderBy(u => u.RegistrationDate)
                .ToListAsync();

            return View(pendingUsers);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveUser(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                TempData["Error"] = "User not found.";
                return RedirectToAction("PendingApprovals");
            }

            var admin = await _userManager.GetUserAsync(User);
            if (admin == null)
            {
                TempData["Error"] = "Admin user not found.";
                return RedirectToAction("PendingApprovals");
            }

            user.IsApproved = true;
            user.ApprovedAt = DateTime.UtcNow;
            user.ApprovedByAdminId = admin.Id;

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                // Send approval email
                try
                {
                    if (!string.IsNullOrEmpty(user.Email))
                    {
                        var emailSubject = "Account Approved - EcoRent";
                        var emailBody = $@"
                            <h2>Welcome to EcoRent!</h2>
                            <p>Dear {user.FirstName} {user.LastName},</p>
                            <p>Your account has been approved! You can now log in and start booking eco-friendly vehicles.</p>
                            <p>Visit our website to explore our fleet of electric and hybrid vehicles.</p>
                            <p>Best regards,<br>EcoRent Team</p>
                        ";

                        await _emailService.SendEmailAsync(user.Email, emailSubject, emailBody);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Email sending failed: {ex.Message}");
                }

                TempData["Message"] = $"User {user.Email} has been approved successfully.";
            }
            else
            {
                TempData["Error"] = "Failed to approve user.";
            }

            return RedirectToAction("PendingApprovals");
        }

        public async Task<IActionResult> EditUser(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                TempData["Error"] = "User not found.";
                return RedirectToAction("PendingApprovals");
            }

            var model = new UserEditViewModel
            {
                UserId = user.Id,
                FirstName = user.FirstName ?? string.Empty,
                LastName = user.LastName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                PhoneNumber = user.PhoneNumber,
                DriverLicenseNumber = user.DriverLicenseNumber,
                Address = user.Address,
                IsApproved = user.IsApproved
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(UserEditViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByIdAsync(model.UserId);
                if (user == null)
                {
                    TempData["Error"] = "User not found.";
                    return RedirectToAction("PendingApprovals");
                }

                user.FirstName = model.FirstName;
                user.LastName = model.LastName;
                user.Email = model.Email;
                user.UserName = model.Email; // Update username to match email
                user.PhoneNumber = model.PhoneNumber;
                user.DriverLicenseNumber = model.DriverLicenseNumber;
                user.Address = model.Address;

                // Handle approval status change
                if (model.IsApproved && !user.IsApproved)
                {
                    user.IsApproved = true;
                    user.ApprovedAt = DateTime.UtcNow;
                    user.ApprovedByAdminId = (await _userManager.GetUserAsync(User))?.Id;

                    // Send approval email
                    try
                    {
                        if (!string.IsNullOrEmpty(user.Email))
                        {
                            var emailSubject = "Account Approved - EcoRent";
                            var emailBody = $@"
                                <h2>Welcome to EcoRent!</h2>
                                <p>Dear {user.FirstName} {user.LastName},</p>
                                <p>Your account has been approved! You can now log in and start booking eco-friendly vehicles.</p>
                                <p>Visit our website to explore our fleet of electric and hybrid vehicles.</p>
                                <p>Best regards,<br>EcoRent Team</p>
                            ";

                            await _emailService.SendEmailAsync(user.Email, emailSubject, emailBody);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Email sending failed: {ex.Message}");
                    }
                }
                else if (!model.IsApproved && user.IsApproved)
                {
                    user.IsApproved = false;
                    user.ApprovedAt = null;
                    user.ApprovedByAdminId = null;
                }

                var result = await _userManager.UpdateAsync(user);
                if (result.Succeeded)
                {
                    TempData["Message"] = "User information updated successfully.";
                    return RedirectToAction("PendingApprovals");
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                }
            }
            return View(model);
        }

        public async Task<IActionResult> ManageBookings(string? status = null)
        {
            var bookings = _db.Bookings
                .Include(b => b.User)
                .Include(b => b.Vehicle)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status))
            {
                bookings = bookings.Where(b => b.Status == status);
            }

            var model = await bookings
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();

            ViewBag.StatusFilter = status;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveBooking(int bookingId)
        {
            var booking = await _db.Bookings.FindAsync(bookingId);
            if (booking == null)
            {
                TempData["Error"] = "Booking not found.";
                return RedirectToAction("ManageBookings");
            }

            var admin = await _userManager.GetUserAsync(User);
            if (admin == null)
            {
                TempData["Error"] = "Admin user not found.";
                return RedirectToAction("ManageBookings");
            }

            booking.Status = "Approved";
            booking.ApprovedByAdminId = admin.Id;
            booking.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            // Send approval email to customer
            var user = await _userManager.FindByIdAsync(booking.UserId);
            if (user != null && !string.IsNullOrEmpty(user.Email))
            {
                try
                {
                    var emailSubject = "Booking Approved - EcoRent";
                    var emailBody = $@"
                        <h2>Booking Approved!</h2>
                        <p>Dear {user.FirstName} {user.LastName},</p>
                        <p>Your booking has been approved and is now confirmed.</p>
                        <p><strong>Booking Details:</strong></p>
                        <ul>
                            <li>Booking ID: {booking.BookingID}</li>
                            <li>Vehicle: {booking.Vehicle?.Name}</li>
                            <li>Start Date: {booking.StartDate:MMM dd, yyyy}</li>
                            <li>End Date: {booking.EndDate:MMM dd, yyyy}</li>
                            <li>Total Amount: ${booking.TotalAmount:F2}</li>
                        </ul>
                        <p>Please arrive at the pickup location on time. Safe travels!</p>
                        <p>Best regards,<br>EcoRent Team</p>
                    ";

                    await _emailService.SendEmailAsync(user.Email, emailSubject, emailBody);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Email sending failed: {ex.Message}");
                }
            }

            TempData["Message"] = "Booking approved successfully.";
            return RedirectToAction("ManageBookings");
        }

        public async Task<IActionResult> ManageExtras()
        {
            var extras = await _db.Extras.OrderBy(e => e.Name).ToListAsync();
            return View(extras);
        }

        [HttpGet]
        public IActionResult CreateExtra()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateExtra(Extra model)
        {
            if (ModelState.IsValid)
            {
                model.CreatedAt = DateTime.UtcNow;
                _db.Extras.Add(model);
                await _db.SaveChangesAsync();
                TempData["Message"] = "Extra service created successfully.";
                return RedirectToAction("ManageExtras");
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> EditExtra(int id)
        {
            var extra = await _db.Extras.FindAsync(id);
            if (extra == null) return NotFound();
            return View(extra);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditExtra(Extra model)
        {
            if (ModelState.IsValid)
            {
                _db.Extras.Update(model);
                await _db.SaveChangesAsync();
                TempData["Message"] = "Extra service updated successfully.";
                return RedirectToAction("ManageExtras");
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleExtraStatus(int id)
        {
            var extra = await _db.Extras.FindAsync(id);
            if (extra == null)
            {
                TempData["Error"] = "Extra not found.";
                return RedirectToAction("ManageExtras");
            }

            extra.IsActive = !extra.IsActive;
            await _db.SaveChangesAsync();

            TempData["Message"] = $"Extra service {(extra.IsActive ? "activated" : "deactivated")} successfully.";
            return RedirectToAction("ManageExtras");
        }
    }

    public class AdminDashboardViewModel
    {
        public int TotalVehicles { get; set; }
        public int TotalBookings { get; set; }
        public int TotalUsers { get; set; }
        public int PendingApprovals { get; set; }
        public int TotalExtras { get; set; }
        public List<Booking> RecentBookings { get; set; } = new();
    }

    public class UserEditViewModel
    {
        public string UserId { get; set; } = string.Empty;

        [Required]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Phone]
        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }

        [Display(Name = "Driver's License Number")]
        [StringLength(20)]
        public string? DriverLicenseNumber { get; set; }

        [Display(Name = "Address")]
        [StringLength(200)]
        public string? Address { get; set; }

        [Display(Name = "Approved")]
        public bool IsApproved { get; set; }
    }
}
