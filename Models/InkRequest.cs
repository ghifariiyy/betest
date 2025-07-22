namespace WarehouseAPI.Models
{
    public class InkRequest
    {
        public int Id { get; set; }

        public int InkCartridgeId { get; set; }
        public InkCartridge InkCartridge { get; set; } = null!;

        public int Quantity { get; set; }
        public string RequestedBy { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public DateTime RequestedDate { get; set; } = DateTime.Now;
        public string PrinterModel { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }
}
