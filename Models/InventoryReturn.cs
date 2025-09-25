using System;

namespace WarehouseAPI.Models
{
    public class InventoryReturn
    {
        public int Id { get; set; }
        public int InventoryItemId { get; set; }
        public int Quantity { get; set; }
        public string ReturnedBy { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public DateTime ReturnedDate { get; set; } = DateTime.Now;

        public string? Condition { get; set; }
        public string? Notes { get; set; }
        
        public InventoryItem? InventoryItem { get; set; }
    }
}