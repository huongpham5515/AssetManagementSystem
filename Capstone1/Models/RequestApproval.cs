using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Capstone.Models
{
    public class RequestApproval
    {
        [Key]
        public int ApprovalID { get; set; }

        public int RequestID { get; set; }
        public int ApproveBy { get; set; }

        [ForeignKey("RequestID")]
        public RequestReportForm Request { get; set; }

        [ForeignKey("ApproveBy")]
        public User Approver { get; set; }
        [MaxLength(255)]
        public string Role { get; set; }
        public RequestStatus Status { get; set; }
        [MaxLength(255)]
        public string Comment { get; set; }
        public DateTime ApprovedRejectedDate { get; set; }
    }
}
