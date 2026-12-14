using System.ComponentModel.DataAnnotations;

namespace RailwayReservation.Models
{
    public class Booking
    {
        [Key]
        public int BookingId { get; set; }

        public int TrainId { get; set; }

        public string BookingReference { get; set; } = "";

        public string PassengerName { get; set; } = "";

        public string PassengerEmail { get; set; } = "";

        public string Phone { get; set; } = "";

        public string PhoneNumber { get; set; } = "";

        public int PassengerAge { get; set; }

        public string Gender { get; set; } = "";

        public DateTime JourneyDate { get; set; }

        public string TravelClass { get; set; } = "";

        public int NumberOfPassengers { get; set; }

        public decimal TotalFare { get; set; }

        public string Status { get; set; } = "Pending";

        // Passenger's selected journey route
        public string FromStation { get; set; } = "";

        public string ToStation { get; set; } = "";

        public DateTime BookingDate { get; set; } = DateTime.Now;

        // Navigation property
        public Train? Train { get; set; }

        public List<BookingPassenger> Passengers { get; set; } = new();
    }
}