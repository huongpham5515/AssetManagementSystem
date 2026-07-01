using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Capstone.Models
{
    public class Work
    {
        [Key]
        public int WorkID { get; set; }

        [Required]
        public int CreateBy { get; set; }
        [ForeignKey("CreateBy")]
        public User Creator { get; set; }
        [MaxLength(255)]

        public int AssetID {  get; set; }
        [ForeignKey("AssetID")]
        public Asset Asset { get; set; }
        public string Name { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime DueDate { get; set; }
        public WorkStatus Status { get; set; }
        [MaxLength(255)]
        public string? description {  get; set; }
        public ICollection<WorkAssigned> Assignments { get; set; }
    }
}
