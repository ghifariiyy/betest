using System;

namespace WarehouseAPI.ViewModels
{
    public class LaptopReportViewModel
    {
        public int No { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public string Ownership { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Condition { get; set; } = string.Empty;
        public string Vendor { get; set; } = string.Empty;
        public byte[]? Photo { get; set; } 
        public string Notes { get; set; } = string.Empty;
    }
}