using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RailwayReservation.Data;
using RailwayReservation.Models;
using RailwayReservation.Services;

namespace RailwayReservation.Pages
{
    public class CancelTicketModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailService;

        public CancelTicketModel(
            ApplicationDbContext context,
            EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        public Booking? Booking { get; set; }

        // ==============================
        // GET - SHOW BOOKING DETAILS
        // ==============================
        public async Task<IActionResult> OnGetAsync(int bookingId)
        {
            int? adminId =
                HttpContext.Session.GetInt32("AdminId");

            if (adminId == null)
            {
                return RedirectToPage("/Admin/Login");
            }

            Booking = await _context.Bookings
                .Include(b => b.Train)
                .Include(b => b.Passengers)
                .FirstOrDefaultAsync(
                    b => b.BookingId == bookingId);

            if (Booking == null)
            {
                return NotFound("Booking not found.");
            }

            return Page();
        }


        // ==============================
        // POST - CANCEL TICKET
        // ==============================
        public async Task<IActionResult> OnPostAsync(
            int bookingId)
        {
            int? adminId =
                HttpContext.Session.GetInt32("AdminId");

            if (adminId == null)
            {
                return RedirectToPage("/Admin/Login");
            }

            // Find admin
            var admin = await _context.AdminUsers
                .FirstOrDefaultAsync(
                    a => a.AdminUserId == adminId.Value);

            if (admin == null)
            {
                HttpContext.Session.Clear();

                return RedirectToPage("/Admin/Login");
            }

            // Find booking
            var booking = await _context.Bookings
                .Include(b => b.Train)
                .Include(b => b.Passengers)
                .FirstOrDefaultAsync(
                    b => b.BookingId == bookingId);

            if (booking == null)
            {
                return NotFound("Booking not found.");
            }

            // Already cancelled?
            if (string.Equals(
                booking.Status,
                "Cancelled",
                StringComparison.OrdinalIgnoreCase))
            {
                TempData["ErrorMessage"] =
                    "This ticket has already been cancelled.";

                return RedirectToPage(
                    "/Admin/BookingHistory");
            }

            // ==============================
            // REFUND AMOUNT
            // ==============================

            decimal refundAmount =
                booking.TotalFare;

            // ==============================
            // CREDIT ADMIN WALLET
            // ==============================

            admin.Balance += refundAmount;

            // ==============================
            // CREATE REFUND TRANSACTION
            // ==============================

            var transaction =
                new BankTransaction
                {
                    BookingId = booking.BookingId,

                    FromAccount =
                        "Passenger (Cancelled Ticket)",

                    ToAccount =
                        "Admin Account",

                    Amount = refundAmount,

                    TransactionDate =
                        DateTime.Now,

                    Status = "Refund"
                };

            _context.BankTransactions.Add(
                transaction);

            // ==============================
            // CHANGE BOOKING STATUS
            // ==============================

            booking.Status = "Cancelled";

            await _context.SaveChangesAsync();


            // ==============================
            // CREATE EMAIL DETAILS
            // ==============================

            string passengerDetails =
                string.Join(
                    Environment.NewLine,
                    booking.Passengers.Select(p =>
                        $"Name: {p.PassengerName} | " +
                        $"Age: {p.Age} | " +
                        $"Gender: {p.Gender} | " +
                        $"Seat: {p.SeatNumber}"));

            string cancellationDetails = $@"

--------------------------------------------------
BOOKING DETAILS
--------------------------------------------------

Booking ID        : {booking.BookingId}
Booking Reference : {booking.BookingReference}

Passenger Name    : {booking.PassengerName}
Passenger Email   : {booking.PassengerEmail}
Phone Number      : {booking.PhoneNumber}

--------------------------------------------------
TRAIN DETAILS
--------------------------------------------------

Train Number      : {booking.Train?.TrainNumber}
Train Name        : {booking.Train?.TrainName}

From              : {booking.FromStation}
To                : {booking.ToStation}

Journey Date      : {booking.JourneyDate:dd-MM-yyyy}

Travel Class      : {booking.TravelClass}

--------------------------------------------------
PASSENGER DETAILS
--------------------------------------------------

{passengerDetails}

--------------------------------------------------
REFUND DETAILS
--------------------------------------------------

Original Ticket Fare : ₹{booking.TotalFare:N2}

Refund Amount        : ₹{refundAmount:N2}

Refund Status        : Successful

--------------------------------------------------
";

            // ==============================
            // GET ADMIN EMAIL
            // ==============================

            string adminEmail = admin.Email;

            // ==============================
            // SEND CANCELLATION EMAIL
            // ==============================

            try
            {
                await _emailService
                    .SendCancellationEmailAsync(
                        booking.PassengerEmail,
                        adminEmail,
                        cancellationDetails);
            }
            catch (Exception)
            {
                // Ticket cancellation is already completed.
                // Email failure should not undo cancellation.
            }

            // ==============================
            // SUCCESS MESSAGE
            // ==============================

            TempData["SuccessMessage"] =
                $"Ticket {booking.BookingReference} " +
                $"cancelled successfully. " +
                $"₹{refundAmount:N2} refunded.";

            return RedirectToPage(
                "/Admin/BookingHistory");
        }
    }
}