
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RailwayReservation.Data;
using RailwayReservation.Models;

namespace RailwayReservation.Pages.Admin
{
    public class VerifyEmailModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public VerifyEmailModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string Email { get; set; } = "";

        [BindProperty]
        public string Otp { get; set; } = "";

        public string Message { get; set; } = "";

        public void OnGet(string email)
        {
            Email = email;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Email = Email.Trim().ToLowerInvariant();

            var admin = await _context.AdminUsers
                .FirstOrDefaultAsync(a => a.Email == Email);

            if (admin == null || admin.EmailConfirmed)
            {
                Message = "Invalid registration or account already verified.";
                return Page();
            }

            if (string.IsNullOrEmpty(admin.OtpHash) ||
                admin.OtpExpiry == null ||
                admin.OtpExpiry.Value < DateTime.UtcNow)
            {
                Message = "OTP expired. Please register again.";
                return Page();
            }

            if (string.IsNullOrEmpty(Otp) ||
                Otp.Length != 6 || !Otp.All(char.IsDigit))
            {
                Message = "Enter a valid six-digit OTP.";
                return Page();
            }

            var hasher = new PasswordHasher<AdminUser>();

            var result = hasher.VerifyHashedPassword(
                admin, admin.OtpHash, Otp);

            if (result == PasswordVerificationResult.Failed)
            {
                Message = "Incorrect OTP.";
                return Page();
            }

            admin.EmailConfirmed = true;
            admin.OtpHash = null;
            admin.OtpExpiry = null;

            await _context.SaveChangesAsync();

            return RedirectToPage("/Admin/Login");
        }
    }
}
