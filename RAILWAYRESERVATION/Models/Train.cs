
using System.ComponentModel.DataAnnotations;

namespace RailwayReservation.Models
{
    public class Train
    {
        public int TrainId { get; set; }

        [Required]
        public string TrainNumber { get; set; } = "";

        [Required]
        public string TrainName { get; set; } = "";

        [Required]
        public string FromStation { get; set; } = "";

        [Required]
        public string ToStation { get; set; } = "";

        public string? DepartureTime { get; set; }

        public string? ArrivalTime { get; set; }

        public decimal Fare { get; set; }
    }
}

