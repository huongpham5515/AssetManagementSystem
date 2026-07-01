using System.ComponentModel.DataAnnotations;

namespace Capstone1.DTOs
{
    public class AddWarehouseDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Address { get; set; }
        public DateTime CreatedDate { get; set; }
        public float? Latitude { get; set; }
        public float? Longitude { get; set; }
        public List<int>? ManagerUserIds { get; set; } = new();
    }
}
