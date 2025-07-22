namespace WarehouseAPI.Dtos
{
    public class InventoryRequestDto
    {
        public string RequestedBy { get; set; }
        public DateTime RequestedDate { get; set; }
        public string Department { get; set; }
        public string Notes { get; set; }
        public List<RequestItemDto> Items { get; set; }
    }

    public class RequestItemDto
    {
        public int InventoryId { get; set; }
        public int Quantity { get; set; }
    }
}
