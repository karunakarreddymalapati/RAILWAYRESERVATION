
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RailwayReservation.Data;
using RailwayReservation.Models;
using System.ComponentModel.DataAnnotations;

namespace RailwayReservation.Pages.Admin
{
    public class SetupModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<AdminUser> _passwordHasher;

        public SetupModel(ApplicationDbContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<AdminUser>();
        }

        [BindProperty]
        [Required(ErrorMessage = "Please enter username.")]
        public string Username { get; set; } = "";

        [BindProperty]
        [Required(ErrorMessage = "Please enter email.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        public string Email { get; set; } = "";

        [BindProperty]
        [Required(ErrorMessage = "Please enter password.")]
        [StringLength(
            12,
            MinimumLength = 8,
            ErrorMessage = "Password must be between 8 and 12 characters.")]
        [RegularExpression(
            @"^(?=.*[A-Z])(?=.*[a-z])(?=.*[0-9])(?=.*[^A-Za-z0-9]).{8,12}$",
            ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter, one number, and one special symbol.")]
        public string Password { get; set; } = "";

        [BindProperty]
        [Required(ErrorMessage = "Please confirm password.")]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = "";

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
            string username = Username.Trim();

            bool emailExists = await _context.AdminUsers
                .AnyAsync(a => a.Email == email);

            if (emailExists)
            {
                ModelState.AddModelError(
                    "Email",
                    "This email is already registered.");

                return Page();
            }

            bool usernameExists = await _context.AdminUsers
                .AnyAsync(a => a.Username == username);

            if (usernameExists)
            {
                ModelState.AddModelError(
                    "Username",
                    "This username is already registered.");

                return Page();
            }

            var admin = new AdminUser
            {
                Username = username,
                Email = email,
                EmailConfirmed = true
            };

            admin.PasswordHash = _passwordHasher.HashPassword(
                admin,
                Password);

            _context.AdminUsers.Add(admin);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Admin registration successful. Please login.";

            return RedirectToPage("/Admin/Login");
        }
    }
}
