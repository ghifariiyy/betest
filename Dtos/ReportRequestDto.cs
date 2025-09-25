using Microsoft.AspNetCore.Http;
using System;

namespace WarehouseAPI.Dtos
{
    public class ReportRequestDto
    {
        public string? StartMonth { get; set; }
        public string? EndMonth { get; set; }
        
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public IFormFile HeaderImage { get; set; } = null!;
    }
}