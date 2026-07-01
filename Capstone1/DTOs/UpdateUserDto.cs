using System.ComponentModel.DataAnnotations;
using Capstone.Models;

namespace Capstone1.DTOs
{
    public class UpdateUserDto
    {
        public int? RoleID { get; set; }
        public int? ManagerID { get; set; }

        public string? Email { get; set; }

        public string? FullName { get; set; }

        public string? Password { get; set; }

        public string? Department { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public string? PhoneNumber { get; set; }

        public string? Gender { get; set; }
        public string? Username { get; set; }
        public string? Avatar { get; set; }
        public UserStatus? Status { get; set; }

    }
}
