using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Capstone.Models
{
    public class DeletedWorkAssigned
    {
        [Key]
        public int DeletedID {  get; set; }
        public int ID { get; set; }

        public int WorkID { get; set; }
        [NotMapped]
        public Work Work { get; set; }

        public int UserID { get; set; }
        [NotMapped]
        public User User { get; set; }

        public DateTime DeletedAt { get; set; }
        public string DeletedBy { get; set; }

    }
}
