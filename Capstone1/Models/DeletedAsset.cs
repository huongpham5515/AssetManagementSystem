using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Capstone.Models
{
    public class DeletedAsset
    {
        [Key]
        public int DeletedID { get; set; }
        public int AssetID { get; set; }
         
        public int? WarehouseID { get; set; }
        [NotMapped]
        public Warehouse Warehouse { get; set; }

         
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
        public DateTime DeletedAt { get; set; }
        public string DeletedBy { get; set; }
    }
}
