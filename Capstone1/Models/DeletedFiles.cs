using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Capstone.Models
{
    public class DeletedFiles
    {
        [Key]
        public int DeletedID { get; set; }
        public int FileID { get; set; }

        public int AssetID { get; set; }
        [NotMapped]
        public Asset Asset { get; set; }
        [MaxLength(255)]
        public string Name { get; set; }
        [MaxLength(255)]
        public string Path { get; set; }
        public long FileSize { get; set; }
        [MaxLength(255)]
        public string CreatedBy { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime DeletedAt { get; set; }
        public string DeletedBy { get; set; }

    }
}
