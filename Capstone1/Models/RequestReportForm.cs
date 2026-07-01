using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Capstone.Models
{
    public class RequestReportForm
    {
        [Key]
        public int RequestID { get; set; }

        public int? AssetID { get; set; }
        public int? WarehouseID { get; set; }
        public int CreatedBy { get; set; }

        [ForeignKey("AssetID")]
        public Asset Asset { get; set; }

        [ForeignKey("WarehouseID")]
        public Warehouse Warehouse { get; set; }

        [ForeignKey("CreatedBy")]
        public User Creator { get; set; }
        public float? NewLatitude { get; set; }
        public float? NewLongitude { get; set; }
        public DateTime CreatedDate { get; set; }
        public RequestStatus CurrentStatus { get; set; }
        [MaxLength(255)]
        public string CurrentStage { get; set; }
        public RequestType Type { get; set; }
        [MaxLength(255)]
        public string Description { get; set; }

        public ICollection<RequestApproval> Approvals { get; set; }
        public ICollection<Notification> Notifications { get; set; }
    }
}
