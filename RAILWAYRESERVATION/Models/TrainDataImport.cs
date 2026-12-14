using System.ComponentModel.DataAnnotations.Schema;

namespace RailwayReservation.Models
{
    public class TrainDataImport
    {
        [Column("Train_No")]
        public string? Train_No { get; set; }

        [Column("train_Name")]
        public string? train_Name { get; set; }

        [Column("islno")]
        public byte islno { get; set; }

        [Column("station_Code")]
        public string? station_Code { get; set; }

        [Column("Station_Name")]
        public string? Station_Name { get; set; }

        [Column("Arrival_time")]
        public TimeSpan? Arrival_time { get; set; }

        [Column("Departure_time")]
        public TimeSpan? Departure_time { get; set; }

        [Column("Distance")]
        public short Distance { get; set; }

        [Column("Source_Station_Code")]
        public string? Source_Station_Code { get; set; }

        [Column("source_Station_Name")]
        public string? source_Station_Name { get; set; }

        [Column("Destination_station_Code")]
        public string? Destination_station_Code { get; set; }

        [Column("Destination_Station_Name")]
        public string? Destination_Station_Name { get; set; }
    }
}