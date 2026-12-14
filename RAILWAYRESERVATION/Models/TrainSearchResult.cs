namespace RailwayReservation.Models
{
    public class TrainSearchResult
    {
        public string TrainNumber { get; set; } = "";
        public string TrainName { get; set; } = "";
        public string FromStation { get; set; } = "";
        public string ToStation { get; set; } = "";
        public string DepartureTime { get; set; } = "";
        public string ArrivalTime { get; set; } = "";
        public int Distance { get; set; }
    }
}