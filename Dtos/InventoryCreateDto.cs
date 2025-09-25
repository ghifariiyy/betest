using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace WarehouseAPI.Dtos
{
    public class InventoryCreateDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        
        public string? Category { get; set; }
        
        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
        
        public string? Ownership { get; set; }
        public string? Condition { get; set; }
        public string? Location { get; set; }
        public string? Description { get; set; }
        public DateTime? DateAdded { get; set; }
        public IFormFile? Photo { get; set; }
    }
}