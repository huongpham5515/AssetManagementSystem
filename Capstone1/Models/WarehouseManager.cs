using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Capstone.Models
{
    public class WarehouseManager
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int WarehouseID { get; set; }
        [ForeignKey("WarehouseID")]
        public Warehouse Warehouse { get; set; }

        [Required]
        public int UserID { get; set; }
        [ForeignKey("UserID")]
        public User User { get; set; }

    }
}
