using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Capstone.Models
{
    public class AssetAssigned
    {
        [Key]
        public int AssignedID { get; set; }

        [Required]
        public int AssetID { get; set; }
        [ForeignKey("AssetID")]
        public Asset Asset { get; set; }

        [Required]
        public int UserID { get; set; }
        [ForeignKey("UserID")]
        public User User { get; set; }

        [Required]
        public int AssignedByID { get; set; }
        [ForeignKey("AssignedByID")]
        public User AssignedBy { get; set; }

        public int Unit { get; set; }
        public DateTime AssignedDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public AssetStatus Status { get; set; }
    }

}
