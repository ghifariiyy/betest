using System;
using System.Collections.Generic;

namespace WarehouseAPI.ViewModels
{
    public class InkReportRowViewModel
    {
        public string Name { get; set; } = string.Empty;
        public Dictionary<DateTime, (int Stock, int Usage)> MonthlyData { get; set; } = new();
    }

    public class CurrentInkStockViewModel
    {
        public string Name { get; set; } = string.Empty;
        public int CurrentStock { get; set; }
    }
}