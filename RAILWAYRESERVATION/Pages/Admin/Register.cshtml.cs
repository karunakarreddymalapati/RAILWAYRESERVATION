
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using RailwayReservation.Data;
using RailwayReservation.Models;

namespace RailwayReservation.Pages.Admin
{
    public class RegisterModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public RegisterModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string Username { get; set; } = "";

        [BindProperty]
        public string Password { get; set; } = "";

        [BindProperty]
        public string ConfirmPassword { get; set; } = "";

        public string Message { get; set; } = "";

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (string.IsNullOrWhiteSpace(Username))
            {
                Message = "Enter a username.";
                return Page();
            }

            if (Password.Length < 12 ||
                !Password.Any(char.IsUpper) ||
                !Password.Any(char.IsLower) ||
                !Password.Any(char.IsDigit) ||
                !Password.Any(c => !char.IsLetterOrDigit(c)))
            {
                Message = "Password must have 12 characters, uppercase, lowercase, a number and a symbol.";
                return Page();
            }

            if (Password != ConfirmPassword)
            {
                Message = "Passwords do not match.";
                return Page();
            }

            if (_context.AdminUsers.Any(a => a.Username == Username.Trim()))
            {
                Message = "Username already exists.";
                return Page();
            }

            var admin = new AdminUser
            {
                Username = Username.Trim()
            };

            admin.PasswordHash =
                new PasswordHasher<AdminUser>()
                    .HashPassword(admin, Password);

            _context.AdminUsers.Add(admin);
            _context.SaveChanges();

            return RedirectToPage("/Admin/Login");
        }
    }
}
