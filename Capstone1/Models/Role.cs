using System.ComponentModel.DataAnnotations;

namespace Capstone.Models
{
    public class Role
    {

        [Key]
        public int RoleID { get; set; }
        public string RoleName { get; set; }
        public ICollection<User> Users { get; set; }
    }
}
