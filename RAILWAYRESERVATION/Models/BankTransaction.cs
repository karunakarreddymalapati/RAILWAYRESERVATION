using System.ComponentModel.DataAnnotations;

namespace RailwayReservation.Models
{
    public class BankTransaction
    {
        [Key]
        public int TransactionId { get; set; }

        public int? BookingId { get; set; }

        public string FromAccount { get; set; } = "";

        public string ToAccount { get; set; } = "";

        public decimal Amount { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.Now;

        public string Status { get; set; } = "Success";
    }
}