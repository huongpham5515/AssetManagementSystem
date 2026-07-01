using System.ComponentModel.DataAnnotations;

namespace Capstone1.DTOs
{
    public class WarehouseDeleteRequestDto
    {
        [Required]
        public int WarehouseID { get; set; }
        public string Reason { get; set; } 
        
    }
}
