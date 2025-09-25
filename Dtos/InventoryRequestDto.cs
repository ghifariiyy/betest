using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WarehouseAPI.Dtos
{
    public class InventoryRequestDto
    {
        [Required]
        public string RequestedBy { get; set; } = string.Empty;
        public DateTime RequestedDate { get; set; }
        [Required]
        public string Department { get; set; } = string.Empty;
        public string? Notes { get; set; }
        [Required]
        public List<RequestItemDto> Items { get; set; } = new(); 
    }

    public class RequestItemDto
    {
        public int InventoryId { get; set; }
        public int Quantity { get; set; }
    }
}