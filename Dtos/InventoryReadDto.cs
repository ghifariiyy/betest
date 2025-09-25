using System;

namespace WarehouseAPI.Dtos
{
    public class InventoryReadDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public DateTime DateAdded { get; set; }

        public string? Category { get; set; }
        public string? Ownership { get; set; }
        public string? PhotoUrl { get; set; }
        public string? Condition { get; set; }
        public string? Location { get; set; }
        public string? Description { get; set; }

    }
}