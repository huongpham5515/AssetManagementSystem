namespace Capstone1.DTOs
{
    public class UpdateWarehouseLocationRequestDto
    {
        public int? WarehouseID { get; set; }
        public float? NewLatitude { get; set; }
        public float? NewLongitude { get; set; }
        public string? Reason {  get; set; }
    }
}
