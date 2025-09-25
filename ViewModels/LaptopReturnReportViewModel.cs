using System;

namespace WarehouseAPI.ViewModels
{
    public class LaptopReturnReportViewModel
    {
        public string LaptopName { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public string ReturnedBy { get; set; } = string.Empty;
        public DateTime ReturnDate { get; set; }
        public string FinalCondition { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }
}