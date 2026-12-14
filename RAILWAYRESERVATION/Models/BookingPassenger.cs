using System.ComponentModel.DataAnnotations;

namespace RailwayReservation.Models
{
    public class BookingPassenger
    {
        [Key]
        public int BookingPassengerId { get; set; }

        public int BookingId { get; set; }

        public string PassengerName { get; set; } = "";

        public int Age { get; set; }

        public string Gender { get; set; } = "";

        public int SeatNumber { get; set; }

        public string CoachNumber { get; set; } = "";

        public string BerthPreference { get; set; } = "";

        public Booking Booking { get; set; } = null!;
    }
}