namespace RailwayReservation.Models
{
    public class SeatInventory
    {
        public int Id { get; set; }

        public string TrainNumber { get; set; } = "";

        public string TravelClass { get; set; } = "";

        public int TotalSeats { get; set; }

        public int BookedSeats { get; set; }

        public decimal Fare { get; set; }

        public int AvailableSeats => TotalSeats - BookedSeats;
    }
}