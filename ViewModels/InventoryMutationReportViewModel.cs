using System.Collections.Generic;
namespace WarehouseAPI.ViewModels {
    public class InventoryMutationReportViewModel {
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Ownership { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public List<InventoryMutationEntryViewModel> Mutations { get; set; } = new List<InventoryMutationEntryViewModel>();
        public byte[]? DocumentationImage { get; set; }
        public string PhotoUrl { get; set; } = string.Empty;
    }
}