using System;

namespace WarehouseAPI.ViewModels
{
    public class ActivityViewModel
    {
        public string Type { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Details { get; set; } = string.Empty;
        public DateTime? Timestamp { get; set; }
    }
}