using System.ComponentModel.DataAnnotations;

namespace Capstone1.DTOs
{
    public class WarehouseLocationRequestChangeDto
    {
        [Required]
        public int WarehouseID { get; set; }

        [Required]
        public float NewLatitude { get; set; }

        [Required]
        public float NewLongitude { get; set; }

        public string Reason { get; set; }
    }
}
