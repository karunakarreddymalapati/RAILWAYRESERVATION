using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RailwayReservation.Data;
using RailwayReservation.Models;

namespace RailwayReservation.Pages.Admin
{
    public class TransactionHistoryModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public TransactionHistoryModel(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public List<BankTransaction> Transactions { get; set; }
            = new List<BankTransaction>();

        public decimal CurrentBalance { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            int? adminId =
                HttpContext.Session.GetInt32("AdminId");

            if (adminId == null)
            {
                return RedirectToPage("/Admin/Login");
            }

            var admin = await _context.AdminUsers
                .FirstOrDefaultAsync(
                    a => a.AdminUserId == adminId.Value);

            if (admin == null)
            {
                HttpContext.Session.Clear();

                return RedirectToPage("/Admin/Login");
            }

            CurrentBalance = admin.Balance;

            Transactions = await _context.BankTransactions
                .OrderByDescending(
                    t => t.TransactionDate)
                .ToListAsync();

            return Page();
        }
    }
}