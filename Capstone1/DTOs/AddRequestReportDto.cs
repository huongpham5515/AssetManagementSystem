using Capstone.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Capstone1.DTOs
{
    public class AddRequestReportDto
    {
        public int AssetID { get; set; }
        public RequestType Type { get; set; }
        [MaxLength(255)]
        public string Description { get; set; }

    }
}
