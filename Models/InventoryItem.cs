using System;
using System.ComponentModel.DataAnnotations;

namespace WarehouseAPI.Models
{
    public class InventoryItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public string? Category { get; set; }
        public string? Ownership { get; set; }
        public string? Condition { get; set; }
        public string? Location { get; set; }
        public string? PhotoUrl { get; set; }
        public string? Description { get; set; }

        public int DisplayOrder { get; set; }
        public DateTime DateAdded { get; set; } = DateTime.UtcNow;
        public DateTime CreatedAt { get; set; }
    }
}