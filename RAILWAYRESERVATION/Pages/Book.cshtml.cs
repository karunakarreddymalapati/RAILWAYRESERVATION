using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RailwayReservation.Data;
using RailwayReservation.Models;

namespace RailwayReservation.Pages
{
    public class BookModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public BookModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public Train? Train { get; set; }

        [BindProperty]
        public int TrainId { get; set; }

        [BindProperty]
        public string PassengerName { get; set; } = "";

        [BindProperty]
        public string PhoneNumber { get; set; } = "";

        [BindProperty]
        public int NumberOfPassengers { get; set; } = 1;

        [BindProperty]
        public DateTime JourneyDate { get; set; } = DateTime.Today;

        // Selected passenger journey route
        [BindProperty(SupportsGet = true)]
        public string FromStation { get; set; } = "";

        [BindProperty(SupportsGet = true)]
        public string ToStation { get; set; } = "";

        public async Task<IActionResult> OnGetAsync(
            int trainId,
            DateTime? journeyDate,
            string fromStation = "",
            string toStation = "")
        {
            TrainId = trainId;

            JourneyDate = journeyDate?.Date ?? DateTime.Today;

            FromStation = fromStation?.Trim() ?? "";
            ToStation = toStation?.Trim() ?? "";

            if (JourneyDate < DateTime.Today)
            {
                return BadRequest(
                    "Journey date cannot be in the past.");
            }

            Train = await _context.Trains
                .FirstOrDefaultAsync(t => t.TrainId == TrainId);

            if (Train == null)
            {
                return NotFound("Train not found.");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(PassengerName) ||
                PassengerName.Trim().Length > 100)
            {
                ModelState.AddModelError(
                    nameof(PassengerName),
                    "Enter a valid passenger name.");
            }

            if (string.IsNullOrWhiteSpace(PhoneNumber) ||
                !System.Text.RegularExpressions.Regex.IsMatch(
                    PhoneNumber,
                    @"^[0-9]{10}$"))
            {
                ModelState.AddModelError(
                    nameof(PhoneNumber),
                    "Enter a valid 10-digit phone number.");
            }

            if (NumberOfPassengers < 1 ||
                NumberOfPassengers > 6)
            {
                ModelState.AddModelError(
                    nameof(NumberOfPassengers),
                    "Choose between 1 and 6 passengers.");
            }

            if (JourneyDate.Date < DateTime.Today)
            {
                ModelState.AddModelError(
                    nameof(JourneyDate),
                    "Journey date cannot be in the past.");
            }

            Train = await _context.Trains
                .FirstOrDefaultAsync(t => t.TrainId == TrainId);

            if (Train == null)
            {
                return NotFound("Train not found.");
            }

            if (string.IsNullOrWhiteSpace(FromStation))
            {
                ModelState.AddModelError(
                    nameof(FromStation),
                    "From station is required.");
            }

            if (string.IsNullOrWhiteSpace(ToStation))
            {
                ModelState.AddModelError(
                    nameof(ToStation),
                    "To station is required.");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var booking = new Booking
            {
                PassengerName = PassengerName.Trim(),

                Phone = PhoneNumber.Trim(),

                PhoneNumber = PhoneNumber.Trim(),

                TrainId = TrainId,

                JourneyDate = JourneyDate.Date,

                NumberOfPassengers = NumberOfPassengers,

                TotalFare = Train.Fare * NumberOfPassengers,

                BookingDate = DateTime.Now,

                Status = "Confirmed",

                // IMPORTANT:
                // Save the passenger's selected route,
                // NOT the train's original route.
                FromStation = FromStation.Trim(),

                ToStation = ToStation.Trim()
            };

            _context.Bookings.Add(booking);

            await _context.SaveChangesAsync();

            return RedirectToPage(
                "/Confirmation",
                new
                {
                    bookingId = booking.BookingId
                });
        }
    }
}