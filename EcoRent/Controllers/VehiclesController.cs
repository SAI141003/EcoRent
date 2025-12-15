using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcoRent.Data;
using EcoRent.Models;
using EcoRent.Services;

namespace EcoRent.Controllers
{
    public class VehiclesController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailService _emailService;

        public VehiclesController(ApplicationDbContext db, UserManager<ApplicationUser> userManager, IEmailService emailService)
        {
            _db = db;
            _userManager = userManager;
            _emailService = emailService;
        }

        public async Task<IActionResult> Index(string? q = null, string? fuelType = null, decimal? minPrice = null, decimal? maxPrice = null, int page = 1, int pageSize = 12)
        {
            var vehicles = _db.Vehicles.AsQueryable();

            if (!string.IsNullOrEmpty(q))
            {
                vehicles = vehicles.Where(v => v.Name.Contains(q) || (v.Make != null && v.Make.Contains(q)) || (v.Model != null && v.Model.Contains(q)));
            }

            if (!string.IsNullOrEmpty(fuelType))
            {
                vehicles = vehicles.Where(v => v.FuelType == fuelType);
            }

            if (minPrice.HasValue)
            {
                vehicles = vehicles.Where(v => v.DailyRate >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                vehicles = vehicles.Where(v => v.DailyRate <= maxPrice.Value);
            }

            var totalItems = await vehicles.CountAsync();
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var dbList = await vehicles
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var result = dbList
                .OrderBy(v => v.DailyRate)
                .Select(v => new Models.VehicleViewModel {
                VehicleID = v.VehicleID,
                Name = v.Name,
                Make = v.Make,
                Model = v.Model,
                Year = v.Year,
                FuelType = v.FuelType,
                DailyRate = v.DailyRate,
                EcoRating = v.EcoRating,
                Status = v.Status,
                ImageUrl = $"/images/vehicles/vehicle_{v.VehicleID}.jpg",
                Persisted = true
            }).ToList();

            var viewModel = new VehicleListViewModel
            {
                Vehicles = result,
                CurrentPage = page,
                TotalPages = totalPages,
                PageSize = pageSize,
                TotalItems = totalItems,
                Query = q,
                FuelType = fuelType,
                MinPrice = minPrice,
                MaxPrice = maxPrice
            };

            return View(viewModel);
        }

        [Authorize]
        public async Task<IActionResult> Details(int id)
        {
            var v = await _db.Vehicles.FirstOrDefaultAsync(vv => vv.VehicleID == id);
            if (v != null)
            {
                var vm = new Models.VehicleViewModel
                {
                    VehicleID = v.VehicleID,
                    Name = v.Name,
                    Make = v.Make,
                    Model = v.Model,
                    Year = v.Year,
                    FuelType = v.FuelType,
                    DailyRate = v.DailyRate,
                    EcoRating = v.EcoRating,
                    Status = v.Status,
                    ImageUrl = $"/images/vehicles/vehicle_{v.VehicleID}.jpg",
                    Persisted = true
                };
                return View(vm);
            }

            return NotFound();
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Book(int vehicleId, DateTime startDate, DateTime endDate)
        {
            if (startDate >= endDate)
            {
                ModelState.AddModelError("", "End date must be after start date.");
                return RedirectToAction("Details", new { id = vehicleId });
            }

            var vehicle = await _db.Vehicles.FindAsync(vehicleId);
            if (vehicle == null || vehicle.Status != "Available")
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            // Calculate total price
            var days = (endDate - startDate).Days;
            var totalPrice = days * vehicle.DailyRate;

            using var transaction = await _db.Database.BeginTransactionAsync();
            try
            {
                var booking = new Booking
                {
                    UserId = user.Id,
                    VehicleID = vehicleId,
                    StartDate = startDate,
                    EndDate = endDate,
                    TotalAmount = totalPrice,
                    Status = "Confirmed", // Set status to confirmed
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _db.Bookings.Add(booking);
                await _db.SaveChangesAsync();

                // Award points for booking
                var pointsEntry = new UserPoints
                {
                    UserId = user.Id,
                    Points = 10, // 10 points per booking
                    Reason = $"Booked {vehicle.Name} for {days} days"
                };
                _db.UserPoints.Add(pointsEntry);
                await _db.SaveChangesAsync();

                // Check for badges
                var totalPoints = await _db.UserPoints.Where(p => p.UserId == user.Id).SumAsync(p => p.Points);
                var earnedBadges = await _db.Badges.Where(b => b.PointsRequired <= totalPoints && !_db.UserBadges.Any(ub => ub.UserId == user.Id && ub.BadgeId == b.Id)).ToListAsync();
                foreach (var badge in earnedBadges)
                {
                    _db.UserBadges.Add(new UserBadge { UserId = user.Id, BadgeId = badge.Id });
                }
                await _db.SaveChangesAsync();

                // Update vehicle status if needed, but for simplicity, leave available

                await transaction.CommitAsync();

                // Send confirmation email
                try
                {
                    if (!string.IsNullOrEmpty(user.Email))
                    {
                        var emailSubject = "Booking Confirmation - EcoRent";
                        var emailBody = $@"
                            <h2>Booking Confirmed!</h2>
                            <p>Dear {user.FirstName} {user.LastName},</p>
                            <p>Your booking has been confirmed. Here are the details:</p>
                            <ul>
                                <li><strong>Vehicle:</strong> {vehicle.Name}</li>
                                <li><strong>Start Date:</strong> {startDate:MMM dd, yyyy}</li>
                                <li><strong>End Date:</strong> {endDate:MMM dd, yyyy}</li>
                                <li><strong>Duration:</strong> {days} days</li>
                                <li><strong>Total Amount:</strong> ${totalPrice:F2}</li>
                                <li><strong>Booking ID:</strong> {booking.BookingID}</li>
                            </ul>
                            <p>You earned 10 EcoRent points for this booking!</p>
                            <p>Thank you for choosing EcoRent for your sustainable transportation needs.</p>
                            <p>Best regards,<br>EcoRent Team</p>
                        ";

                        await _emailService.SendEmailAsync(user.Email, emailSubject, emailBody);
                    }
                }
                catch (Exception ex)
                {
                    // Log email error but don't fail the booking
                    Console.WriteLine($"Email sending failed: {ex.Message}");
                }

                TempData["Message"] = $"Booking successful! You earned 10 points. Total points: {totalPoints + 10}";
                return RedirectToAction("Index");
            }
            catch
            {
                await transaction.RollbackAsync();
                TempData["Error"] = "Booking failed. Please try again.";
                return RedirectToAction("Details", new { id = vehicleId });
            }
        }
    }
}
