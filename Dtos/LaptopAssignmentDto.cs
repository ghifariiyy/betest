using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

public class LaptopAssignmentDto
{
    [Required] public int LaptopId { get; set; }
    [Required] public string AssignedTo { get; set; } = string.Empty;
    public DateTime? AssignedDate { get; set; }
    [Required] public string Department { get; set; } = string.Empty;
    public IFormFile? Photo { get; set; }
    public IFormFile? AssignmentLetter { get; set; }
}