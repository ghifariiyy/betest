namespace WarehouseAPI.Dtos
{
    public class InventoryReturnDto
    {
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Ownership { get; set; } = string.Empty;
        public string Condition { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string PhotoUrl { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public DateTime ReturnedDate { get; set; }

        public string ReturnedBy { get; set; } = string.Empty;   
        public string Department { get; set; } = string.Empty;  
    }
}
