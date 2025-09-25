
using Microsoft.AspNetCore.Http; 
using System;                   


using Microsoft.AspNetCore.Http; 
using System;                   

namespace WarehouseAPI.Dtos
{
    public class InventoryUpdateDto
    {
        public string? Name { get; set; } 
        public string? Category { get; set; } 
        public int Quantity { get; set; } 
        public string? Ownership { get; set; } 
        public string? Condition { get; set; } 
        public string? Location { get; set; } 
        public string? Description { get; set; } 
        public DateTime? DateAdded { get; set; } 
        public IFormFile? Photo { get; set; } 
    }
}