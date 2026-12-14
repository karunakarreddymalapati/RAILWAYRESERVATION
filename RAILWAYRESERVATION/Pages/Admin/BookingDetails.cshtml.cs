using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RailwayReservation.Data;
using RailwayReservation.Models;

namespace RailwayReservation.Pages.Admin
{
    public class BookingDetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public BookingDetailsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public Booking? Booking { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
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
                .FirstOrDefaultAsync(b =>
                    b.BookingId == id);

            if (Booking == null)
            {
                return Page();
            }

            return Page();
        }
    }
}