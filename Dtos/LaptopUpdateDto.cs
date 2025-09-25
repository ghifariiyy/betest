using Microsoft.AspNetCore.Http;
using System;

namespace WarehouseAPI.Dtos
{
    public class LaptopUpdateDto
    {
        public string? LaptopName { get; set; } 
        public string? Brand { get; set; }
        public string? Type { get; set; }
        public string? SerialNumber { get; set; }
        public string? Processor { get; set; }
        public string? RAM { get; set; } 
        public string? Storage { get; set; }
        public string? os { get; set; }
        public string? Ownership { get; set; }
        public string? Condition { get; set; }
        public string? Vendor { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public string? Warranty { get; set; }
        public string? Notes { get; set; }
        public IFormFile? Photo { get; set; }
        
        public string? Status { get; set; }
    }
}