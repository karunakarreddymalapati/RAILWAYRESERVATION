namespace RailwayReservation.Models
{
    public class PaymentOtp
    {
        public int Id { get; set; }

        public int BookingId { get; set; }

        public string OtpHash { get; set; } = "";

        public DateTime ExpiresAt { get; set; }

        public int Attempts { get; set; }

        public bool IsVerified { get; set; }

        public bool IsUsed { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}