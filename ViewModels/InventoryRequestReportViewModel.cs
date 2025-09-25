using System;

namespace WarehouseAPI.ViewModels
{
    public class InventoryRequestReportViewModel
    {
        public string ItemName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public string RequestedBy { get; set; } = string.Empty;
        public DateTime RequestedDate { get; set; }
        public string Department { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }
}