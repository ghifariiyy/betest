namespace WarehouseAPI.Models
{
    public class Laptop
    {
        public int Id { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public string Processor { get; set; } = string.Empty;
        public string RAM { get; set; } = string.Empty;
        public string Storage { get; set; } = string.Empty;
        public string OS { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Condition { get; set; } = string.Empty;
        public string Vendor { get; set; } = string.Empty;
        public string Ownership { get; set; } = string.Empty;
        public string AssignedTo { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public DateTime? PurchaseDate { get; set; }
        public string Warranty { get; set; } = string.Empty;
        public string Photo { get; set; } = string.Empty; // Foto URL
        public string Notes { get; set; } = string.Empty;
    }
}
