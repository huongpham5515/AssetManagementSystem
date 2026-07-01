using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Capstone.Models
{
    public class User
    {
        [Key]
        public int UserID { get; set; }

        public int? ManagerID { get; set; }
        [ForeignKey("ManagerID")]
        public User Manager { get; set; }

        [Required]
        public int RoleID { get; set; }
        [ForeignKey("RoleID")]
        public Role Role { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required]
        public string Password { get; set; }

        public string Department { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public string PhoneNumber { get; set; }

        public string Gender { get; set; }

        [Required]
        public string Username { get; set; }

        public string? Avatar { get; set; }
        public UserStatus Status { get; set; }

        public string? OtpCode { get; set; }
        public DateTime? OtpExpiry { get; set; }

        public ICollection<Asset> Assets { get; set; }
        public ICollection<AssetAssigned> AssetAssignments { get; set; }
        public ICollection<WorkAssigned> WorkAssignments { get; set; }
        public ICollection<Notification> Notifications { get; set; }
        public ICollection<WarehouseManager> Warehouses { get; set; }
        public ICollection<RequestReportForm> RequestForms { get; set; }
        public ICollection<RequestApproval> RequestApprovals { get; set; }
    }
}
