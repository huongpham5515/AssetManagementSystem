using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Capstone.Models
{
    public class DeletedAssetAssigned
    {
        [Key]
        public int DeletedID {  get; set; }
        public int AssignedID { get; set; }

   
        public int AssetID { get; set; }
        [NotMapped]
        public Asset Asset { get; set; }

      
        public int UserID { get; set; }
        [NotMapped]
        public User User { get; set; }

        public int AssignedByID { get; set; }
        [NotMapped]
        public User AssignedBy { get; set; }

        public int Unit {  get; set; }
        public DateTime AssignedDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public AssetStatus Status { get; set; }
        public DateTime DeletedAt { get; set; }
        public string DeletedBy { get; set; }
    }
}
