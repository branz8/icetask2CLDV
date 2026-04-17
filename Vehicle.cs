using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kias_Kar_Kompany.Models
{
    public class Vehicle
    {
        [Key]
        public int VehicleId { get; set; }
        public required string VehicleName { get; set; }
        public required string VehicleModel { get; set; }
        public required int VehiclePrice { get; set; }
        public required string VehicleType { get; set; } = "Sedan";
        public string? VehicleImageURL { get; set; }

        // Foreign key to Manufacturer
        [Display(Name = "Manufacturer")]
        public int ManufacturerId { get; set; }

        [ForeignKey("ManufacturerId")]
        public Manufacturer? Manufacturer { get; set; }
    }
}
