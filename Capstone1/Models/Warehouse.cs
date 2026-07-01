using System.ComponentModel.DataAnnotations;

namespace Capstone.Models
{
    public class Warehouse
    {
        [Key]
        public int WarehouseID { get; set; }

        [Required]
        public string Name { get; set; }
        [MaxLength(255)]
        public string Description { get; set; }
        [MaxLength(255)]
        public string Address { get; set; }
        public DateTime CreatedDate { get; set; }
        public float? Latitude { get; set; }
        public float? Longitude { get; set; }

        public ICollection<Asset> Assets { get; set; }
        public ICollection<WarehouseManager> Managers { get; set; }
        public ICollection<RequestReportForm> RequestReportForms { get; set; }
        public ICollection<AssetMovement> AssetMovementsFrom { get; set; }
        public ICollection<AssetMovement> AssetMovementsTo { get; set; }
    }
}
