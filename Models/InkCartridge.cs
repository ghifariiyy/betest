namespace WarehouseAPI.Models
{
    public class InkCartridge
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public string PrinterModel { get; set; } = string.Empty;
        public DateTime DateAdded { get; set; } = DateTime.Now;
        public DateTime CreatedAt { get; set; }
        public int DisplayOrder { get; set; }
    }
}
