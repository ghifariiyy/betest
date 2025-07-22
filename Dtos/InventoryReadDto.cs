namespace WarehouseAPI.Dtos
{
    public class InventoryReadDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Ownership { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public string PhotoUrl { get; set; } = string.Empty;
        public string Condition { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
