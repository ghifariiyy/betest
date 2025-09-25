using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace WarehouseAPI.Dtos
{
    public class InventoryManualReturnDto
    {
        [Required]
        public string ItemName { get; set; } = string.Empty;
        
        [Required]
        public string Category { get; set; } = string.Empty;
        
        [Required]
        public string Condition { get; set; } = string.Empty;

        public string? Ownership { get; set; }
        public string? Location { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Required]
        public string ReturnedBy { get; set; } = string.Empty;

        [Required]
        public string Department { get; set; } = string.Empty;

        [Required]
        public DateTime ReturnedDate { get; set; }

        public string? Description { get; set; }

        public IFormFile? Photo { get; set; }
    }
}