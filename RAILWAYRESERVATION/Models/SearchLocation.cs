using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RailwayReservation.Models
{
    public class SearchLocation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string LocationName { get; set; } = "";

        [Column(TypeName = "decimal(10,7)")]
        public decimal Latitude { get; set; }

        [Column(TypeName = "decimal(10,7)")]
        public decimal Longitude { get; set; }
    }
}