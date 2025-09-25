
using System;
using System.Collections.Generic;

namespace WarehouseAPI.ViewModels
{
    public class InventoryReportRowViewModel
    {
        public string? Name { get; set; }
        public string? Ownership { get; set; }
        public string? Location { get; set; }
        public string? PhotoUrl { get; set; }

        public byte[]? DocumentationImage { get; set; }

        public Dictionary<DateTime, int> MonthlyCounts { get; set; } = new Dictionary<DateTime, int>();
    }
}