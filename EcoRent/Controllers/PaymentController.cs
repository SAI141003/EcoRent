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
    public class PaymentController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailService _emailService;

        public PaymentController(ApplicationDbContext db, UserManager<ApplicationUser> userManager, IEmailService emailService)
        {
            _db = db;
            _userManager = userManager;
            _emailService = emailService;
        }

        public async Task<IActionResult> ProcessPayment(int bookingId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var booking = await _db.Bookings
                .Include(b => b.Vehicle)
                .Include(b => b.BookingExtras!)
                .ThenInclude(be => be.Extra!)
                .FirstOrDefaultAsync(b => b.BookingID == bookingId && b.UserId == userId && b.Status == "Approved");

            if (booking == null)
            {
                TempData["Error"] = "Booking not found or not eligible for payment.";
                return RedirectToAction("Dashboard", "Customer");
            }

            // Check if payment already exists
            var existingPayment = await _db.Payments
                .FirstOrDefaultAsync(p => p.BookingID == bookingId);

            if (existingPayment != null)
            {
                TempData["Error"] = "Payment has already been processed for this booking.";
                return RedirectToAction("BookingDetails", "Customer", new { bookingId });
            }

            var paymentViewModel = new PaymentViewModel
            {
                Booking = booking,
                Amount = booking.TotalAmount
            };

            return View(paymentViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessPayment(PaymentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // Re-populate the booking data
                var bookingForView = await _db.Bookings
                    .Include(b => b.Vehicle)
                    .Include(b => b.BookingExtras!)
                    .ThenInclude(be => be.Extra!)
                    .FirstOrDefaultAsync(b => b.BookingID == model.BookingID);

                model.Booking = bookingForView;
                return View(model);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                TempData["Error"] = "User not authenticated.";
                return RedirectToAction("Login", "Account");
            }

            var booking = await _db.Bookings
                .FirstOrDefaultAsync(b => b.BookingID == model.BookingID && b.UserId == userId && b.Status == "Approved");

            if (booking == null)
            {
                TempData["Error"] = "Booking not found.";
                return RedirectToAction("Dashboard", "Customer");
            }

            // Check if payment already exists
            var existingPayment = await _db.Payments
                .FirstOrDefaultAsync(p => p.BookingID == model.BookingID);

            if (existingPayment != null)
            {
                TempData["Error"] = "Payment has already been processed.";
                return RedirectToAction("BookingDetails", "Customer", new { bookingId = model.BookingID });
            }

            // Create payment record
            var payment = new Payment
            {
                BookingID = model.BookingID,
                Amount = booking.TotalAmount,
                Method = model.PaymentMethod,
                PaymentDate = DateTime.UtcNow,
                Status = "Completed", // In a real app, this would be "Pending" until payment processor confirms
                TransactionRef = GenerateTransactionId()
            };

            _db.Payments.Add(payment);

            // Update booking status to Active
            booking.Status = "Active";
            booking.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            // Send payment confirmation email
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null && !string.IsNullOrEmpty(user.Email))
            {
                try
                {
                    var emailSubject = "Payment Confirmed - EcoRent";
                    var emailBody = $@"
                        <h2>Payment Successful!</h2>
                        <p>Dear {user.FirstName} {user.LastName},</p>
                        <p>Your payment has been processed successfully. Your booking is now active!</p>
                        <p><strong>Payment Details:</strong></p>
                        <ul>
                            <li>Booking ID: {booking.BookingID}</li>
                            <li>Transaction ID: {payment.TransactionRef}</li>
                            <li>Amount Paid: ${payment.Amount:F2}</li>
                            <li>Payment Method: {payment.Method}</li>
                            <li>Vehicle: {booking.Vehicle?.Name}</li>
                            <li>Rental Period: {booking.StartDate:MMM dd, yyyy} - {booking.EndDate:MMM dd, yyyy}</li>
                        </ul>
                        <p><strong>Pickup Instructions:</strong></p>
                        <p>Please arrive at our location 15 minutes before your scheduled pickup time. Bring:</p>
                        <ul>
                            <li>Your driver's license</li>
                            <li>Credit card for security deposit</li>
                            <li>Any additional documentation if required</li>
                        </ul>
                        <p>Safe travels and thank you for choosing EcoRent!</p>
                        <p>Best regards,<br>EcoRent Team</p>
                    ";

                    await _emailService.SendEmailAsync(user.Email, emailSubject, emailBody);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Email sending failed: {ex.Message}");
                }
            }

            TempData["Message"] = $"Payment processed successfully! Transaction ID: {payment.TransactionRef}";
            return RedirectToAction("BookingDetails", "Customer", new { bookingId = model.BookingID });
        }

        public async Task<IActionResult> PaymentHistory()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var payments = await _db.Payments
                .Include(p => p.Booking!)
                .ThenInclude(b => b!.Vehicle!)
                .Where(p => p.Booking != null && p.Booking.UserId == userId)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();

            return View(payments);
        }

        private string GenerateTransactionId()
        {
            // Generate a unique transaction ID
            return $"TXN-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
        }
    }
}
