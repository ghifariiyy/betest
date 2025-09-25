using System;

namespace WarehouseAPI.ViewModels
{
    public class LaptopAssignmentReportViewModel
    {
        public string LaptopName { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public string AssignedTo { get; set; } = string.Empty;
        public DateTime AssignedDate { get; set; }
        public string Department { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }
}