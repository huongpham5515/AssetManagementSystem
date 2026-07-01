using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Capstone.Models
{
    public class DeletedRequestReportForm
    {
        [Key]
        public int DeletedID { get; set; }
        public int RequestID { get; set; }

        public int? AssetID { get; set; }
        public int? WarehouseID { get; set; }
        public float? NewLatitude { get; set; }
        public float? NewLongitude { get; set; }
        public int CreatedBy { get; set; }
        [NotMapped]
        public Asset Asset { get; set; }
        [NotMapped]
        public Warehouse Warehouse { get; set; }
        [NotMapped]
        public User Creator { get; set; }

        public DateTime CreatedDate { get; set; }
        public RequestStatus CurrentStatus { get; set; }
        [MaxLength(255)]
        public string CurrentStage { get; set; }
        public RequestType Type { get; set; }
        [MaxLength(255)]
        public string Description { get; set; }

        public DateTime DeletedAt { get; set; }
        public string DeletedBy { get; set; }
    }
}
