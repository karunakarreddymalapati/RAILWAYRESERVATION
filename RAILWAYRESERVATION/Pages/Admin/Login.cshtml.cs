using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RailwayReservation.Data;
using RailwayReservation.Models;
using System.ComponentModel.DataAnnotations;

namespace RailwayReservation.Pages.Admin
{
    public class LoginModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<AdminUser> _passwordHasher;

        public LoginModel(ApplicationDbContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<AdminUser>();
        }

        [BindProperty]
        [Required(ErrorMessage = "Please enter email.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        public string Email { get; set; } = "";

        [BindProperty]
        [Required(ErrorMessage = "Please enter password.")]
        public string Password { get; set; } = "";

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            string email = Email.Trim().ToLower();

            var admin = await _context.AdminUsers
                .FirstOrDefaultAsync(a => a.Email == email);

            if (admin == null)
            {
                ModelState.AddModelError(
                    "",
                    "Invalid email or password.");

                return Page();
            }

            if (string.IsNullOrWhiteSpace(admin.PasswordHash))
            {
                ModelState.AddModelError(
                    "",
                    "This admin account does not have a valid password.");

                return Page();
            }

            var result = _passwordHasher.VerifyHashedPassword(
                admin,
                admin.PasswordHash,
                Password);

            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(
                    "",
                    "Invalid email or password.");

                return Page();
            }

            if (!admin.EmailConfirmed)
            {
                ModelState.AddModelError(
                    "",
                    "Please verify your email before login.");

                return Page();
            }

            HttpContext.Session.SetInt32("AdminId", admin.AdminUserId);

            return RedirectToPage("/Search");
        }
    }
}