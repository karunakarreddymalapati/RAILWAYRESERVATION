using System.ComponentModel.DataAnnotations;

namespace RailwayReservation.Models
{
    public class AdminUser
    {
        public int AdminUserId { get; set; }

        [Required]
        public string Username { get; set; } = "";

        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        public string PasswordHash { get; set; } = "";

        public bool EmailConfirmed { get; set; } = false;

        public string? OtpHash { get; set; }

        public DateTime? OtpExpiry { get; set; }

        public decimal Balance { get; set; } = 10000;
    }
}