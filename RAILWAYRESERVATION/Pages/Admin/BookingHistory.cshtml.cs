using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RailwayReservation.Data;
using RailwayReservation.Models;

namespace RailwayReservation.Pages.Admin
{
    public class BookingHistoryModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public BookingHistoryModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Booking> Bookings { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            int? adminId =
                HttpContext.Session.GetInt32("AdminId");

            if (adminId == null)
            {
                return RedirectToPage("/Admin/Login");
            }

            Bookings = await _context.Bookings
                .Include(b => b.Train)
                .Include(b => b.Passengers)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();

            return Page();
        }
    }
}