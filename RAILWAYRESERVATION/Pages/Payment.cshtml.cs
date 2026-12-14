using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RailwayReservation.Data;
using RailwayReservation.Models;
using RailwayReservation.Services;

namespace RailwayReservation.Pages
{
    public class PaymentModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailService;

        private const string AdminEmail =
            "karunakarreddymalapati@gmail.com";

        public PaymentModel(
            ApplicationDbContext context,
            EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        [BindProperty(SupportsGet = true)]
        public int BookingId { get; set; }

        [BindProperty]
        public string Otp { get; set; } = "";

        public Booking? Booking { get; set; }


        // =========================================================
        // LOAD PAYMENT PAGE
        // =========================================================

        public async Task<IActionResult> OnGetAsync()
        {
            Booking = await _context.Bookings
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    b => b.BookingId == BookingId);

            if (Booking == null)
            {
                return NotFound("Booking not found.");
            }

            if (string.Equals(
                Booking.Status,
                "Confirmed",
                StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToPage(
                    "/ConfirmedTicket",
                    new { bookingId = BookingId });
            }

            if (string.Equals(
                Booking.Status,
                "Cancelled",
                StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(
                    "This booking has already been cancelled.");
            }

            return Page();
        }


        // =========================================================
        // SEND OTP
        // =========================================================

        public async Task<IActionResult> OnPostSendOtpAsync()
        {
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(
                    b => b.BookingId == BookingId);

            if (booking == null)
            {
                return NotFound("Booking not found.");
            }

            if (string.Equals(
                booking.Status,
                "Confirmed",
                StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToPage(
                    "/ConfirmedTicket",
                    new { bookingId = BookingId });
            }

            if (string.Equals(
                booking.Status,
                "Cancelled",
                StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError(
                    "",
                    "This booking has already been cancelled.");

                Booking = booking;

                return Page();
            }

            string passengerEmail =
                booking.PassengerEmail?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(passengerEmail))
            {
                ModelState.AddModelError(
                    "",
                    "Passenger email is missing.");

                Booking = booking;

                return Page();
            }


            // Generate 6 digit OTP
            string otp = RandomNumberGenerator
                .GetInt32(100000, 1000000)
                .ToString();


            // Hash OTP
            string otpHash = Convert.ToHexString(
                SHA256.HashData(
                    Encoding.UTF8.GetBytes(otp)));


            // Find existing OTP
            var existingOtp =
                await _context.PaymentOtps
                    .FirstOrDefaultAsync(
                        o => o.BookingId == BookingId);


            if (existingOtp == null)
            {
                existingOtp = new PaymentOtp
                {
                    BookingId = BookingId
                };

                _context.PaymentOtps.Add(existingOtp);
            }


            existingOtp.OtpHash = otpHash;

            existingOtp.ExpiresAt =
                DateTime.UtcNow.AddMinutes(5);

            existingOtp.Attempts = 0;

            existingOtp.IsVerified = false;

            existingOtp.IsUsed = false;

            existingOtp.CreatedAt =
                DateTime.UtcNow;


            await _context.SaveChangesAsync();


            try
            {
                // Send OTP to passenger and admin
                await _emailService.SendOtpToBothAsync(
                    passengerEmail,
                    AdminEmail,
                    otp);

                TempData["Message"] =
                    "OTP sent to passenger and admin emails.";
            }
            catch
            {
                existingOtp.IsUsed = true;

                await _context.SaveChangesAsync();

                ModelState.AddModelError(
                    "",
                    "Email could not be sent. Check Gmail configuration.");

                Booking = booking;

                return Page();
            }


            return RedirectToPage(
                new
                {
                    bookingId = BookingId
                });
        }


        // =========================================================
        // VERIFY OTP AND PROCESS PAYMENT
        // =========================================================

        public async Task<IActionResult> OnPostVerifyOtpAsync()
        {
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(
                    b => b.BookingId == BookingId);

            if (booking == null)
            {
                return NotFound("Booking not found.");
            }


            if (string.Equals(
                booking.Status,
                "Confirmed",
                StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToPage(
                    "/ConfirmedTicket",
                    new { bookingId = BookingId });
            }


            if (string.Equals(
                booking.Status,
                "Cancelled",
                StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError(
                    "",
                    "This booking has already been cancelled.");

                Booking = booking;

                return Page();
            }


            // Get OTP
            var otpRecord =
                await _context.PaymentOtps
                    .FirstOrDefaultAsync(
                        o => o.BookingId == BookingId);


            if (otpRecord == null ||
                otpRecord.IsUsed ||
                otpRecord.IsVerified)
            {
                ModelState.AddModelError(
                    "",
                    "Please request a new OTP.");

                Booking = booking;

                return Page();
            }


            // Check expiry
            if (otpRecord.ExpiresAt < DateTime.UtcNow)
            {
                otpRecord.IsUsed = true;

                await _context.SaveChangesAsync();

                ModelState.AddModelError(
                    "",
                    "OTP expired. Request a new OTP.");

                Booking = booking;

                return Page();
            }


            // Maximum attempts
            if (otpRecord.Attempts >= 3)
            {
                otpRecord.IsUsed = true;

                await _context.SaveChangesAsync();

                ModelState.AddModelError(
                    "",
                    "Maximum OTP attempts exceeded.");

                Booking = booking;

                return Page();
            }


            // Entered OTP
            string enteredOtp =
                (Otp ?? "").Trim();


            if (string.IsNullOrWhiteSpace(enteredOtp) ||
                enteredOtp.Length != 6 ||
                !enteredOtp.All(char.IsDigit))
            {
                otpRecord.Attempts++;

                if (otpRecord.Attempts >= 3)
                {
                    otpRecord.IsUsed = true;
                }

                await _context.SaveChangesAsync();

                ModelState.AddModelError(
                    "",
                    "Enter the valid 6-digit OTP.");

                Booking = booking;

                return Page();
            }


            // Hash entered OTP
            string enteredHash =
                Convert.ToHexString(
                    SHA256.HashData(
                        Encoding.UTF8.GetBytes(enteredOtp)));


            bool valid =
                CryptographicOperations.FixedTimeEquals(
                    Convert.FromHexString(enteredHash),
                    Convert.FromHexString(otpRecord.OtpHash));


            if (!valid)
            {
                otpRecord.Attempts++;

                if (otpRecord.Attempts >= 3)
                {
                    otpRecord.IsUsed = true;
                }

                await _context.SaveChangesAsync();

                ModelState.AddModelError(
                    "",
                    "Incorrect OTP.");

                Booking = booking;

                return Page();
            }


            // =====================================================
            // DATABASE TRANSACTION
            // =====================================================

            await using var transaction =
                await _context.Database
                    .BeginTransactionAsync();

            try
            {
                int? adminId =
                    HttpContext.Session.GetInt32("AdminId");


                if (adminId == null)
                {
                    throw new Exception(
                        "Admin is not logged in.");
                }


                var admin =
                    await _context.AdminUsers
                        .FirstOrDefaultAsync(
                            a => a.AdminUserId == adminId.Value);


                if (admin == null)
                {
                    throw new Exception(
                        "Admin account not found.");
                }


                decimal amount =
                    booking.TotalFare;


                if (amount <= 0)
                {
                    throw new Exception(
                        "Invalid booking amount.");
                }


                // =================================================
                // CHECK ADMIN WALLET BALANCE
                // =================================================

                if (admin.Balance < amount)
                {
                    throw new Exception(
                        $"Insufficient admin wallet balance. " +
                        $"Available balance: ₹{admin.Balance:N2}");
                }


                // =================================================
                // DEBIT ADMIN WALLET
                // =================================================

                admin.Balance -= amount;


                // =================================================
                // RECORD PAYMENT TRANSACTION
                // =================================================

                _context.BankTransactions.Add(
                    new BankTransaction
                    {
                        BookingId =
                            booking.BookingId,

                        FromAccount =
                            "Admin Account",

                        ToAccount =
                            "Passenger (Ticket Payment)",

                        Amount =
                            amount,

                        TransactionDate =
                            DateTime.Now,

                        Status =
                            "Success"
                    });


                // =================================================
                // MARK OTP VERIFIED
                // =================================================

                otpRecord.IsVerified = true;

                otpRecord.IsUsed = true;


                // =================================================
                // CONFIRM BOOKING
                // =================================================

                booking.Status = "Confirmed";


                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();

                ModelState.AddModelError(
                    "",
                    "Payment failed. Please try again.");

                Booking = booking;

                return Page();
            }


            // =====================================================
            // RELOAD BOOKING WITH TRAIN + PASSENGERS
            // =====================================================

            var confirmedBooking =
                await _context.Bookings
                    .Include(b => b.Train)
                    .Include(b => b.Passengers)
                    .FirstOrDefaultAsync(
                        b => b.BookingId == BookingId);


            if (confirmedBooking == null)
            {
                return NotFound(
                    "Confirmed booking not found.");
            }


            // =====================================================
            // CREATE COMPLETE EMAIL DETAILS
            // =====================================================

            var emailBuilder = new StringBuilder();


            emailBuilder.AppendLine(
                "RAILWAY RESERVATION - TICKET CONFIRMATION");

            emailBuilder.AppendLine(
                "========================================");

            emailBuilder.AppendLine();

            emailBuilder.AppendLine(
                $"Booking ID       : {confirmedBooking.BookingId}");

            emailBuilder.AppendLine(
                $"Booking Reference: {confirmedBooking.BookingReference}");

            emailBuilder.AppendLine();

            emailBuilder.AppendLine(
                "TRAIN DETAILS");

            emailBuilder.AppendLine(
                "----------------------------------------");

            emailBuilder.AppendLine(
                $"Train Number : {confirmedBooking.Train?.TrainNumber}");

            emailBuilder.AppendLine(
                $"Train Name   : {confirmedBooking.Train?.TrainName}");

            emailBuilder.AppendLine(
                $"From         : {confirmedBooking.FromStation}");

            emailBuilder.AppendLine(
                $"To           : {confirmedBooking.ToStation}");

            emailBuilder.AppendLine(
                $"Journey Date : {confirmedBooking.JourneyDate:dd-MM-yyyy}");

            emailBuilder.AppendLine(
                $"Travel Class : {confirmedBooking.TravelClass}");

            emailBuilder.AppendLine();

            emailBuilder.AppendLine(
                "PASSENGER DETAILS");

            emailBuilder.AppendLine(
                "----------------------------------------");


            foreach (var passenger in confirmedBooking.Passengers)
            {
                emailBuilder.AppendLine(
                    $"Name       : {passenger.PassengerName}");

                emailBuilder.AppendLine(
                    $"Age        : {passenger.Age}");

                emailBuilder.AppendLine(
                    $"Gender     : {passenger.Gender}");

                emailBuilder.AppendLine(
                    $"Seat Number: {passenger.SeatNumber}");

                emailBuilder.AppendLine();
            }


            emailBuilder.AppendLine(
                "CONTACT DETAILS");

            emailBuilder.AppendLine(
                "----------------------------------------");

            emailBuilder.AppendLine(
                $"Passenger Name : {confirmedBooking.PassengerName}");

            emailBuilder.AppendLine(
                $"Email          : {confirmedBooking.PassengerEmail}");

            emailBuilder.AppendLine(
                $"Phone          : {confirmedBooking.PhoneNumber}");

            emailBuilder.AppendLine();

            emailBuilder.AppendLine(
                "PAYMENT DETAILS");

            emailBuilder.AppendLine(
                "----------------------------------------");

            emailBuilder.AppendLine(
                $"Total Fare     : ₹{confirmedBooking.TotalFare:N2}");

            emailBuilder.AppendLine(
                "Payment Status : Successful");

            emailBuilder.AppendLine(
                "Booking Status : Confirmed");

            emailBuilder.AppendLine();

            emailBuilder.AppendLine(
                "========================================");

            emailBuilder.AppendLine(
                "Thank you for booking with Railway Reservation.");

            emailBuilder.AppendLine(
                "Railway Reservation Team");

            emailBuilder.AppendLine(
                "========================================");


            string bookingDetails =
                emailBuilder.ToString();


            // =====================================================
            // SEND CONFIRMATION EMAIL
            // =====================================================

            try
            {
                await _emailService.SendBookingConfirmationAsync(
                    confirmedBooking.PassengerEmail,
                    AdminEmail,
                    bookingDetails);

                TempData["EmailMessage"] =
                    "Ticket confirmation email sent successfully to the passenger.";
            }
            catch
            {
                // Payment is already successful.
                // Email failure should not cancel booking.

                TempData["EmailMessage"] =
                    "Ticket confirmed, but confirmation email could not be sent.";
            }


            // =====================================================
            // GO TO CONFIRMED TICKET
            // =====================================================

            return RedirectToPage(
                "/ConfirmedTicket",
                new
                {
                    bookingId = BookingId
                });
        }
    }
}