namespace WarehouseAPI.Dtos
{
    public class InkRequestDto
    {
        public string RequestedBy { get; set; } = string.Empty;
        public DateTime RequestedDate { get; set; }
        public string Department { get; set; } = string.Empty;
        public string PrinterModel { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;

        public List<InkRequestItemDto> Items { get; set; } = new();
    }

    public class InkRequestItemDto
    {
        public int InkId { get; set; }
        public int Quantity { get; set; }
    }
}
