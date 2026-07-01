using System.ComponentModel.DataAnnotations;

namespace Capstone.Models
{
    public class DeletedWarehouse
    {
        [Key]
        public int DeletedID { get; set; }
        public int WarehouseID { get; set; }

        public string Name { get; set; }
        [MaxLength(255)]
        public string Description { get; set; }
        [MaxLength(255)]
        public string Address { get; set; }
        public DateTime CreatedDate { get; set; }
        public float? Latitude { get; set; }
        public float? Longitude { get; set; }

        public DateTime DeletedAt { get; set; }
        public string DeletedBy { get; set; }
    }
}
