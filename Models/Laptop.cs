using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WarehouseAPI.Models
{
    public class Laptop
    {
        [Key] public int Id { get; set; }
        [Required] public string laptopName { get; set; } = string.Empty;
        [Required] public string Brand { get; set; } = string.Empty;
        [Required] public string Type { get; set; } = string.Empty;
        [Required] public string SerialNumber { get; set; } = string.Empty;
        public string? Processor { get; set; }
        public string? RAM { get; set; }
        public string? Storage { get; set; }
        public string? os { get; set; }
        public string? Status { get; set; }
        public string? Ownership { get; set; }
        public string? Condition { get; set; }
        public string? Vendor { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? Warranty { get; set; }
        public string? Notes { get; set; }
        public string? PhotoUrl { get; set; }
        public ICollection<LaptopAssignment> Assignments { get; set; } = new List<LaptopAssignment>();
        public ICollection<LaptopReturn> Returns { get; set; } = new List<LaptopReturn>();
    }
}