
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WarehouseAPI.Models
{
    public class LaptopReturn
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int LaptopId { get; set; } 
        public string? AssignedTo { get; set; }
        public DateTime ReturnedDate { get; set; }
        public string? Department { get; set; }
        public string? Condition { get; set; } 
        public string? Notes { get; set; }    
        public string? PhotoUrl { get; set; } 

        public string? laptopName { get; set; }
        public string? Brand { get; set; }
        public string? Type { get; set; }
        public string? SerialNumber { get; set; }
        public string? Processor { get; set; }
        public string? RAM { get; set; }
        public string? Storage { get; set; }
        public string? os { get; set; }
        public string? Ownership { get; set; }
        public string? Vendor { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public string? Warranty { get; set; }

        [ForeignKey("LaptopId")]
        public Laptop Laptop { get; set; } = default!;
    }
}