using System;

namespace WarehouseAPI.ViewModels
{
    public class LowStockItemViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public string Type { get; set; } = string.Empty; 
    }

    public class AssetDistributionViewModel
    {
        public string AssetType { get; set; } = string.Empty;
        public int Count { get; set; }
    }
}