using Capstone.Models;

namespace Capstone1.DTOs
{
    public class UpdateWorkDto
    {
        public int? AssetID { get; set; }
        public string? Name { get; set; }
        public DateTime? DueDate { get; set; }
        public string? Description { get; set; }
        public WorkStatus? Status { get; set; }
        public int? AssignedUserID { get; set; }
        public List<int>? AssignedStaffIds { get; set; } = new();
    }
}
