using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Capstone.Models
{
    public class Asset
    {
        [Key]
        public int AssetID { get; set; }

        public int? WarehouseID { get; set; }
        [ForeignKey("WarehouseID")]
        public Warehouse Warehouse { get; set; }

        [Required]
        [MaxLength(255)]
        public string Name { get; set; }
        public int Code { get; set; }
        [MaxLength(255)]
        public string Owner { get; set; }
        [MaxLength(255)]
        public string Position { get; set; }
        public DateTime DateOfPurchase { get; set; }
        public decimal Price { get; set; }
        [MaxLength(255)]
        public string Unit { get; set; }
        public string Currency { get; set; }
        public string? Note { get; set; }
        public AssetStatus Status { get; set; }
        [MaxLength(255)]
        public string Purpose { get; set; }
        [MaxLength(255)]
        public string Supplier { get; set; }
        [MaxLength(255)]
        public int WarrantyDuration { get; set; }
        [MaxLength(255)]
        public string WarrantyDepartment { get; set; }
        public int quantity { get; set; }

        public int AvailableQuantity { get; set; }
        public float? Latitude { get; set; }
        public float? Longitude { get; set; }

        public bool? isInWarehouse { get; set; }

        public ICollection<AssetAssigned> AssetAssignments { get; set; }
        public ICollection<Files> Files { get; set; }
        public ICollection<AssetMovement> Movements { get; set; }
        public ICollection<RequestReportForm> RequestReports { get; set; }
    }
}
