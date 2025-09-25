using System;

namespace WarehouseAPI.ViewModels
{
    public class InventoryReturnReportViewModel
    {
        public string ItemName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public string ReturnedBy { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public DateTime ReturnedDate { get; set; }
        public string Condition { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }
}