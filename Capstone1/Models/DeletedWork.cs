using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Capstone.Models
{
    public class DeletedWork
    {
        [Key]
        public int DeletedID {  get; set; }
        public int WorkID { get; set; }

        public int CreateBy { get; set; }
        [NotMapped]
        public User Creator { get; set; }
        [MaxLength(255)]

        public int AssetID {  get; set; }
        [NotMapped]
        public Asset Asset { get; set; }
        public string Name { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime DueDate { get; set; }
        public WorkStatus Status { get; set; }
        [MaxLength(255)]
        public string? description { get; set; }

        public DateTime DeletedAt { get; set; }
        public string DeletedBy { get; set; }
    }
}
