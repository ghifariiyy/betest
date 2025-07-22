namespace WarehouseAPI.Models
{
    public class LaptopAssignment
    {
        public int Id { get; set; }

        public int LaptopId { get; set; }
        public Laptop Laptop { get; set; } = null!;

        public string AssignedTo { get; set; } = string.Empty;
        public DateTime AssignedDate { get; set; } = DateTime.Now;
        public string Department { get; set; } = string.Empty;
        public string PhotoUrl { get; set; } = string.Empty;
        public string LetterUrl { get; set; } = string.Empty;
    }
}
