using System.ComponentModel.DataAnnotations;

namespace RailwayReservation.Models
{
    public class BankAccount
    {
        [Key]
        public int BankAccountId { get; set; }

        public string AccountName { get; set; } = "";

        public decimal Balance { get; set; }
    }
}