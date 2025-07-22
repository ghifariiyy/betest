namespace WarehouseAPI.Dtos
{
    public class LaptopReadDto
    {
        public int Id { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string SerialNumber { get; set; }
        public string Processor { get; set; }
        public string RAM { get; set; }
        public string Storage { get; set; }
        public string OS { get; set; }
        public string Status { get; set; }
        public string Condition { get; set; }
        public string Photo { get; set; }  // Foto URL
        public string Vendor { get; set; }
        public string Ownership { get; set; }
        public string AssignedTo { get; set; }
        public string Department { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public string Warranty { get; set; }
        public string Notes { get; set; }
    }
}
