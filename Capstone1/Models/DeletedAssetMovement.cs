using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Capstone.Models
{
    public class DeletedAssetMovement
    {
        [Key]
        public int DeletedID {  get; set; }
        
        public int MovementID { get; set; }

        public int AssetID { get; set; }
        [NotMapped]
        public Asset Asset { get; set; }

        public int? FromWarehouseID { get; set; }
        [NotMapped]
        public Warehouse FromWarehouse { get; set; }
        public int ToWarehouseID { get; set; }
        [NotMapped]
        public Warehouse ToWarehouse { get; set; }
        public DateTime MoveDate { get; set; }
        public DateTime DeletedAt { get; set; }
        public string DeletedBy { get; set; }
    }
}
