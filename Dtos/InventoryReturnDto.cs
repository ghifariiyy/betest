using System;
using System.ComponentModel.DataAnnotations;

namespace WarehouseAPI.Dtos
{
    public class InventoryReturnDto
    {
        [Required]
        public int InventoryRequestItemId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int QuantityToReturn { get; set; }

        [Required]
        public int ReturnedById { get; set; }
        
        public string? Department { get; set; }

        public DateTime? ReturnedDate { get; set; }
        
        [Required]
        public string Condition { get; set; } = string.Empty;
        
        public string? Notes { get; set; }
    }
}