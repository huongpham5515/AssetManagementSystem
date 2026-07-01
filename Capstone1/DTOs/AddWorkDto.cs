namespace Capstone1.DTOs
{
    public class AddWorkDto
    {
        public int AssetID { get; set; }
        public string Name { get; set; }
        public DateTime DueDate { get; set; }
        public string Description { get; set; }
        public int? AssignedUserID { get; set; }
        public List<int>? AssignedStaffIds { get; set; } = new();
    }
}
