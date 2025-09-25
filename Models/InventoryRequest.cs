namespace WarehouseAPI.Models
{
    public class InventoryRequest
    {
        public int Id { get; set; }
        public string RequestedBy { get; set; } = "";
        public DateTime RequestedDate { get; set; }
        public string Department { get; set; } = "";
        public string Notes { get; set; } = "";

        public List<InventoryRequestItem> Items { get; set; } = new();
    }

    public class InventoryRequestItem
    {
        public int Id { get; set; }
        public int InventoryRequestId { get; set; }
        public int InventoryId { get; set; }
        public int Quantity { get; set; }

        public bool IsActive { get; set; } = true;

        public InventoryRequest? Request { get; set; }

        public InventoryItem? InventoryItem { get; set; }
    }
}
