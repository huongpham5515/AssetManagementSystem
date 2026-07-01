using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Capstone.Models
{
    public class WorkAssigned
    {
        [Key]
        public int ID { get; set; }

        public int WorkID { get; set; }
        [ForeignKey("WorkID")]
        public Work Work { get; set; }

        public int UserID { get; set; }
        [ForeignKey("UserID")]
        public User User { get; set; }

    }
}
