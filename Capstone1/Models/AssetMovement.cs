using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Capstone.Models
{
    public class AssetMovement
    {
        [Key]
        public int MovementID { get; set; }

        [Required]
        public int AssetID { get; set; }
        [ForeignKey("AssetID")]
        [JsonIgnore]
        public Asset Asset { get; set; }

        public int?  FromWarehouseID { get; set; }
        [ForeignKey("FromWarehouseID")]
        public Warehouse FromWarehouse { get; set; }
        public int ToWarehouseID { get; set; }
        [ForeignKey("ToWarehouseID")]
        public Warehouse ToWarehouse { get; set; }
        public DateTime MoveDate { get; set; }
    }
}
