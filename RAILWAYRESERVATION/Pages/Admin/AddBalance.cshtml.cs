using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RailwayReservation.Data;
using RailwayReservation.Models;

namespace RailwayReservation.Pages.Admin
{
    public class AddBalanceModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public AddBalanceModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public decimal Amount { get; set; }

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

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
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

            if (Amount <= 0)
            {
                ModelState.AddModelError(
                    "Amount",
                    "Please enter an amount greater than zero.");

                return Page();
            }

            // Add money to Admin Balance
            admin.Balance += Amount;

            // Record transaction
            _context.BankTransactions.Add(
                new BankTransaction
                {
                    BookingId = null,

                    FromAccount =
                        "Admin Balance Top-up",

                    ToAccount =
                        "Admin Account",

                    Amount = Amount,

                    TransactionDate =
                        DateTime.Now,

                    Status = "Success"
                });

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                $"₹{Amount:N2} added successfully to your admin balance.";

            return RedirectToPage("/Search");
        }
    }
}