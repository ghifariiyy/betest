using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

public class LaptopCreateDto
{
    [Required] public string laptopName { get; set; } = string.Empty;
    [Required] public string Brand { get; set; } = string.Empty;
    [Required] public string Type { get; set; } = string.Empty;
    [Required] public string SerialNumber { get; set; } = string.Empty;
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
}