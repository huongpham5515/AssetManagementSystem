using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Capstone.Models
{
    public class DeletedUser
    {
        [Key]
        public int DeletedID {  get; set; }
        public int UserID { get; set; }

        public int? ManagerID { get; set; }
        [NotMapped]
        public User Manager { get; set; }

        public int RoleID { get; set; }
        [NotMapped]
        public Role Role { get; set; }

        public string Email { get; set; }

        public string FullName { get; set; }

        public string Password { get; set; }

        public string Department { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public string PhoneNumber { get; set; }

        public string Gender { get; set; }
        public string Username { get; set; }
        public string? Avatar { get; set; }
        public UserStatus Status { get; set; }
        public DateTime DeletedAt { get; set; }
        public string DeletedBy { get; set; }
    }
}
