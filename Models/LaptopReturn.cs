namespace WarehouseAPI.Models
{
    public class LaptopReturn
    {
        public int Id { get; set; }

        public int LaptopId { get; set; }
        public Laptop Laptop { get; set; } = null!;

        public DateTime ReturnedDate { get; set; } = DateTime.Now;
        public string Department { get; set; } = string.Empty;
        public string Condition { get; set; } = string.Empty;
        public string PhotoUrl { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }
}
