using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RailwayReservation.Models
{
    public class StationLocation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string StationCode { get; set; } = "";

        [Required]
        [MaxLength(200)]
        public string StationName { get; set; } = "";

        [Column(TypeName = "decimal(10,7)")]
        public decimal Latitude { get; set; }

        [Column(TypeName = "decimal(10,7)")]
        public decimal Longitude { get; set; }
    }
}