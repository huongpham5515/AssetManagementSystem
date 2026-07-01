using Capstone.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Capstone1.DTOs
{
    public class AssetAssignedDto
    {
        public int AssetID { get; set; }

        public int UserID { get; set; }

        public int Unit { get; set; }
        public DateTime AssignedDate { get; set; }
    }
}