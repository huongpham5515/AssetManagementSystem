using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Capstone.Models
{
    public class DeletedWarehouseManager
    {
        [Key]
        public int DeletedID {  get; set; }
        public int Id { get; set; }
        public int WarehouseID { get; set; }
        [NotMapped]
        public Warehouse Warehouse { get; set; }

        public int UserID { get; set; }
        [NotMapped]
        public User User { get; set; }

        public DateTime DeletedAt { get; set; }
        public string DeletedBy { get; set; }

    }
}
