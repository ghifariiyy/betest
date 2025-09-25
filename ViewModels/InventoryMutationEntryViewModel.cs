using System;
namespace WarehouseAPI.ViewModels {
    public class InventoryMutationEntryViewModel {
        public DateTime Date { get; set; }
        public string Description { get; set; } = string.Empty;
        public int In { get; set; }
        public int Out { get; set; }
        public int Balance { get; set; }
    }
}