using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Capstone.Models
{
    public class DeletedRequestApproval
    {
        [Key]
        public int DeletedID { get; set; }
        public int ApprovalID { get; set; }

        public int RequestID { get; set; }
        public int ApproveBy { get; set; }
        [NotMapped]
        public RequestReportForm Request { get; set; }
        [NotMapped]
        public User Approver { get; set; }
        [MaxLength(255)]
        public string Role { get; set; }
        public RequestStatus Status { get; set; }
        [MaxLength(255)]
        public string Comment { get; set; }
        public DateTime ApprovedRejectedDate { get; set; }
        public DateTime DeletedAt { get; set; }
        public string DeletedBy { get; set; }
    }
}
