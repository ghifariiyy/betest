using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

public class LaptopReturnDto
{
    [Required] public int LaptopId { get; set; }
    public DateTime? ReturnedDate { get; set; }
    public string? Department { get; set; }
    [Required] public string? Condition { get; set; }
    public string? Notes { get; set; }
    public IFormFile? Photo { get; set; }
}