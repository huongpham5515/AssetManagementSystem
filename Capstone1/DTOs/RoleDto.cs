using System.ComponentModel.DataAnnotations;

namespace Capstone1.DTOs
{
    public class RoleDto
    {
        [Required]
        public string RoleName { get; set; }
    }
}
