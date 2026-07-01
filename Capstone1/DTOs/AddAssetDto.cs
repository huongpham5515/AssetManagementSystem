using Capstone.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Capstone1.DTOs
{
    public class AddAssetDto
    {
        public string Name { get; set; }
        public int Code { get; set; } 
        public string Position { get; set; }
        public DateTime DateOfPurchase { get; set; }
        public decimal Price { get; set; }
        
        public string Unit { get; set; }
        public string Currency { get; set; }
        public string? Note { get; set; }
        public string Purpose { get; set; }
        
        public string Supplier { get; set; }
        public int Quantity { get; set; }
        
        public int WarrantyDuration { get; set; }
        
        public string WarrantyDepartment { get; set; }
        public float? Latitude { get; set; }
        public float? Longitude { get; set; }
    }
}
