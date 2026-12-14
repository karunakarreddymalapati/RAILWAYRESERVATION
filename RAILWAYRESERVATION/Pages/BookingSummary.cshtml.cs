
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RailwayReservation.Data;
using RailwayReservation.Models;

namespace RailwayReservation.Pages
{
    public class BookingSummaryModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public BookingSummaryModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public Booking? Booking { get; set; }

        public async Task<IActionResult> OnGetAsync(int bookingId)
        {
            Booking = await _context.Bookings
                .Include(b => b.Train)
                .Include(b => b.Passengers)
                .FirstOrDefaultAsync(b => b.BookingId == bookingId);

            if (Booking == null)
            {
                return NotFound("Booking not found.");
            }

            return Page();
        }
    }
}
