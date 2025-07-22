using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WarehouseAPI.Data;
using WarehouseAPI.Models;
using System.IO;
using Microsoft.Extensions.Logging;


namespace WarehouseAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LaptopController : ControllerBase
    {
        private readonly ILogger<LaptopController> _logger;
        public LaptopController(WarehouseContext context, ILogger<LaptopController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var laptops = await _context.Laptops.OrderBy(l => l.Id).ToListAsync();
                return Ok(laptops);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching laptops.");
                return StatusCode(500, "Internal Server Error");
            }
        }

        // POST: api/laptop/upload
        [HttpPost("upload")]
        public async Task<IActionResult> AddLaptop([FromForm] LaptopCreateDto laptopDto, [FromForm] IFormFile photo)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var laptop = new Laptop
            {
                Brand = laptopDto.Brand,
                Model = laptopDto.Model,
                SerialNumber = laptopDto.SerialNumber,
                Processor = laptopDto.Processor,
                RAM = laptopDto.RAM,
                Storage = laptopDto.Storage,
                OS = laptopDto.OS,
                Status = laptopDto.Status,
                Condition = laptopDto.Condition,
                Vendor = laptopDto.Vendor,
                Ownership = laptopDto.Ownership,
                AssignedTo = laptopDto.AssignedTo,
                Department = laptopDto.Department,
                PurchaseDate = laptopDto.PurchaseDate,
                Warranty = laptopDto.Warranty,
                Notes = laptopDto.Notes
            };

            // Validasi foto dan upload
            if (photo != null && photo.Length > 0)
            {
                var fileName = $"{Guid.NewGuid()}_{photo.FileName}";
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "laptops", fileName);

                // Buat folder jika belum ada
                var directory = Path.GetDirectoryName(filePath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await photo.CopyToAsync(stream);
                }

                // Simpan URL foto di database
                laptop.Photo = $"/uploads/laptops/{fileName}";
            }

            _context.Laptops.Add(laptop);
            await _context.SaveChangesAsync();

            return Ok(laptop);
        }


        // PUT: api/laptop/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateLaptop(int id, [FromBody] Laptop laptop)
        {
            var existingLaptop = await _context.Laptops.FindAsync(id);
            if (existingLaptop == null) return NotFound();

            existingLaptop.Brand = laptop.Brand;
            existingLaptop.Model = laptop.Model;
            existingLaptop.SerialNumber = laptop.SerialNumber;
            existingLaptop.Processor = laptop.Processor;
            existingLaptop.RAM = laptop.RAM;
            existingLaptop.Storage = laptop.Storage;
            existingLaptop.OS = laptop.OS;
            existingLaptop.Status = laptop.Status;
            existingLaptop.Condition = laptop.Condition;
            existingLaptop.Vendor = laptop.Vendor;
            existingLaptop.Ownership = laptop.Ownership;
            existingLaptop.AssignedTo = laptop.AssignedTo;
            existingLaptop.Department = laptop.Department;
            existingLaptop.PurchaseDate = laptop.PurchaseDate;
            existingLaptop.Warranty = laptop.Warranty;
            existingLaptop.Photo = laptop.Photo;
            existingLaptop.Notes = laptop.Notes;

            await _context.SaveChangesAsync();

            return Ok(existingLaptop);
        }

        // DELETE: api/laptop/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLaptop(int id)
        {
            var laptop = await _context.Laptops.FindAsync(id);
            if (laptop == null) return NotFound();

            _context.Laptops.Remove(laptop);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Laptop deleted successfully" });
        }
    }
}
