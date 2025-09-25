using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WarehouseAPI.Data;
using WarehouseAPI.Models;
using WarehouseAPI.Dtos;
using System;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.Extensions.Logging;
using System.IO;
using System.Globalization;
using WarehouseAPI.ViewModels;
using WarehouseAPI.Reports;
using System.Collections.Generic;
using QuestPDF.Fluent;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;

namespace WarehouseAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LaptopController : ControllerBase
    {
        private readonly WarehouseContext _context;
        private readonly ILogger<LaptopController> _logger;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public LaptopController(WarehouseContext context, ILogger<LaptopController> logger, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _logger = logger;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateLaptop(int id, [FromForm] LaptopUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var laptop = await _context.Laptops.FindAsync(id);

            if (laptop == null)
            {
                return NotFound(new { message = $"Laptop with ID {id} not found." });
            }

            laptop.laptopName = dto.LaptopName ?? laptop.laptopName;
            laptop.Brand = dto.Brand ?? laptop.Brand;
            laptop.Type = dto.Type ?? laptop.Type;
            laptop.SerialNumber = dto.SerialNumber ?? laptop.SerialNumber;
            laptop.Processor = dto.Processor ?? laptop.Processor;
            laptop.RAM = dto.RAM ?? laptop.RAM;
            laptop.Storage = dto.Storage ?? laptop.Storage;
            laptop.os = dto.os ?? laptop.os;
            laptop.Status = dto.Status ?? laptop.Status;
            laptop.Ownership = dto.Ownership ?? laptop.Ownership;
            laptop.PurchaseDate = dto.PurchaseDate ?? laptop.PurchaseDate;
            laptop.Warranty = dto.Warranty ?? laptop.Warranty;
            laptop.Vendor = dto.Vendor ?? laptop.Vendor;
            laptop.Condition = dto.Condition ?? laptop.Condition;
            laptop.Notes = dto.Notes ?? laptop.Notes;
            
            if (dto.Photo != null)
            {
                if (!string.IsNullOrEmpty(laptop.PhotoUrl))
                {
                    try
                    {
                        var oldFilePath = Path.Combine(_webHostEnvironment.WebRootPath, laptop.PhotoUrl.TrimStart('/'));
                        if (System.IO.File.Exists(oldFilePath))
                        {
                            System.IO.File.Delete(oldFilePath);
                        }
                    }
                    catch (Exception ex)
                    {
                         _logger.LogWarning(ex, "Could not delete old photo file: {path}", laptop.PhotoUrl);
                    }
                }
                
                laptop.PhotoUrl = await UploadFileAsync(dto.Photo, "laptops");
            }

            try
            {
                await _context.SaveChangesAsync();
                _logger.LogInformation("Laptop with ID {LaptopId} was updated.", id);
            }
            catch (DbUpdateConcurrencyException)
            {
                return StatusCode(500, "A concurrency error occurred.");
            }

            return NoContent();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllLaptops()
        {
            try
            {
                var laptops = await _context.Laptops.OrderBy(l => l.Id).ToListAsync();
                return Ok(laptops);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all laptops.");
                return StatusCode(500, "An internal server error occurred.");
            }
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetLaptopById(int id)
        {
            var laptop = await _context.Laptops.FindAsync(id);
            if (laptop == null)
            {
                return NotFound(new { message = "Laptop not found" });
            }
            return Ok(laptop);
        }

        [HttpPost]
        public async Task<IActionResult> AddLaptop([FromForm] LaptopCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            
            try
            {
                var newLaptop = new Laptop
                {
                    laptopName = dto.laptopName,
                    Brand = dto.Brand,
                    Type = dto.Type,
                    SerialNumber = dto.SerialNumber,
                    Processor = dto.Processor,
                    RAM = dto.RAM,
                    Storage = dto.Storage,
                    os = dto.os,
                    Status = "available",
                    Ownership = dto.Ownership,
                    Condition = dto.Condition,
                    Vendor = dto.Vendor,
                    PurchaseDate = dto.PurchaseDate,
                    Warranty = dto.Warranty,
                    Notes = dto.Notes,
                    PhotoUrl = await UploadFileAsync(dto.Photo, "laptops")
                };

                await _context.Laptops.AddAsync(newLaptop);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("New laptop added with ID {LaptopId}", newLaptop.Id);
                return CreatedAtAction(nameof(GetLaptopById), new { id = newLaptop.Id }, newLaptop);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while adding a new laptop.");
                return StatusCode(500, "An internal server error occurred.");
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteLaptop(int id)
        {
            var laptop = await _context.Laptops.FindAsync(id);
            if (laptop == null)
            {
                return NotFound(new { message = "Laptop not found" });
            }
            
            _context.Laptops.Remove(laptop);
            await _context.SaveChangesAsync();
            
            _logger.LogInformation("Laptop with ID {LaptopId} was deleted.", id);
            return Ok(new { message = "Laptop deleted successfully" });
        }
        
        [HttpPost("assign")]
        public async Task<IActionResult> AssignLaptop([FromForm] LaptopAssignmentDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var laptop = await _context.Laptops.FindAsync(dto.LaptopId);
                if (laptop == null) return NotFound(new { message = $"Laptop with ID {dto.LaptopId} not found." });
                if (laptop.Status?.ToLower() != "available") return BadRequest(new { message = $"Laptop '{laptop.laptopName}' is not available." });

                laptop.Status = "assigned";
                _context.Laptops.Update(laptop);

                var assignmentLog = new LaptopAssignment
                {
                    LaptopId = laptop.Id,
                    AssignedTo = dto.AssignedTo,
                    Department = dto.Department,
                    AssignedDate = dto.AssignedDate ?? DateTime.UtcNow,
                    PhotoUrl = await UploadFileAsync(dto.Photo, "assignments/photos"),
                    LetterUrl = await UploadFileAsync(dto.AssignmentLetter, "assignments/letters"),
                    laptopName = laptop.laptopName,
                    Brand = laptop.Brand,
                    Type = laptop.Type,
                    SerialNumber = laptop.SerialNumber,
                    Processor = laptop.Processor,
                    RAM = laptop.RAM,
                    Storage = laptop.Storage,
                    os = laptop.os,
                    Ownership = laptop.Ownership,
                    Condition = laptop.Condition,
                    Vendor = laptop.Vendor,
                    PurchaseDate = laptop.PurchaseDate,
                    Warranty = laptop.Warranty,
                    Notes = laptop.Notes
                };
                await _context.LaptopAssignments.AddAsync(assignmentLog);
                
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                
                _logger.LogInformation("Laptop {LaptopId} was assigned to {AssignedTo}.", dto.LaptopId, dto.AssignedTo);
                return Ok(new { message = "Laptop assigned successfully." });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error assigning laptop {LaptopId}", dto.LaptopId);
                return StatusCode(500, "An internal server error occurred.");
            }
        }
    
        [HttpPost("return")]
        public async Task<IActionResult> ReturnLaptop([FromForm] LaptopReturnDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var laptop = await _context.Laptops.FindAsync(dto.LaptopId);
                if (laptop == null) return NotFound(new { message = $"Laptop with ID {dto.LaptopId} not found." });
                if (laptop.Status?.ToLower() != "assigned") return BadRequest(new { message = $"Laptop '{laptop.laptopName}' is not currently assigned." });

                var lastAssignment = await _context.LaptopAssignments
                    .Where(a => a.LaptopId == laptop.Id)
                    .OrderByDescending(a => a.AssignedDate)
                    .FirstOrDefaultAsync();

                laptop.Status = "available";
                laptop.Condition = dto.Condition;
                laptop.Notes = dto.Notes;
                _context.Laptops.Update(laptop);

                var returnLog = new LaptopReturn
                {
                    LaptopId = laptop.Id,
                    ReturnedDate = dto.ReturnedDate ?? DateTime.UtcNow,
                    Condition = dto.Condition,
                    Notes = dto.Notes,
                    Department = dto.Department ?? lastAssignment?.Department,
                    AssignedTo = lastAssignment?.AssignedTo,
                    PhotoUrl = await UploadFileAsync(dto.Photo, "returns"),
                    laptopName = laptop.laptopName,
                    Brand = laptop.Brand,
                    Type = laptop.Type,
                    SerialNumber = laptop.SerialNumber,
                    Processor = laptop.Processor,
                    RAM = laptop.RAM,
                    Storage = laptop.Storage,
                    os = laptop.os,
                    Ownership = laptop.Ownership,
                    Vendor = laptop.Vendor,
                    PurchaseDate = laptop.PurchaseDate,
                    Warranty = laptop.Warranty
                };
                await _context.LaptopReturns.AddAsync(returnLog);
                
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                
                _logger.LogInformation("Laptop {LaptopId} was returned.", dto.LaptopId);
                return Ok(new { message = "Laptop returned successfully." });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error returning laptop {LaptopId}", dto.LaptopId);
                return StatusCode(500, "An internal server error occurred.");
            }
        }
        
        private async Task<string?> UploadFileAsync(IFormFile? file, string subfolder)
        {
            if (file == null || file.Length == 0) return null;
            var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
            var directoryPath = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", subfolder);
            if (!Directory.Exists(directoryPath)) Directory.CreateDirectory(directoryPath);
            var filePath = Path.Combine(directoryPath, fileName);
            await using (var stream = new FileStream(filePath, FileMode.Create)) {
                await file.CopyToAsync(stream);
            }
            return $"/uploads/{subfolder}/{fileName}";
        }
        
        [HttpPost("reports/laptops-pdf")]
        public async Task<IActionResult> DownloadLaptopsReport([FromForm] ReportRequestDto dto)
        {
            if (dto.HeaderImage == null)
                return BadRequest("Header gambar wajib diisi.");

            try
            {
                byte[] headerImageBytes;
                using (var ms = new MemoryStream()) { await dto.HeaderImage.CopyToAsync(ms); headerImageBytes = ms.ToArray(); }

                var allLaptops = await _context.Laptops.OrderBy(l => l.Id).ToListAsync();
                
                var data = new List<LaptopReportViewModel>();
                int counter = 1;
                foreach (var laptop in allLaptops)
                {
                    data.Add(new LaptopReportViewModel
                    {
                        No = counter++,
                        Name = laptop.laptopName ?? "",
                        Brand = laptop.Brand ?? "",
                        Type = laptop.Type ?? "",
                        SerialNumber = laptop.SerialNumber ?? "",
                        Ownership = laptop.Ownership ?? "",
                        Status = laptop.Status ?? "",
                        Condition = laptop.Condition ?? "",
                        Vendor = laptop.Vendor ?? "",
                        Photo = GetImageBytes(laptop.PhotoUrl),
                        Notes = laptop.Notes ?? ""
                    });
                }

                var document = new LaptopReportDocument(data, headerImageBytes);
                var pdfBytes = document.GeneratePdf();
                var fileName = $"Laporan_Laptop_Gudang ICT_{DateTime.Now:yyyyMMdd}.pdf";
                return File(pdfBytes, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal membuat Laporan Master Laptop.");
                return StatusCode(500, "Terjadi kesalahan server.");
            }
        }
        
        [HttpPost("reports/assignments-pdf")]
        public async Task<IActionResult> DownloadAssignmentsReport([FromForm] ReportRequestDto dto)
        {
            if (dto.HeaderImage == null || string.IsNullOrEmpty(dto.StartMonth) || string.IsNullOrEmpty(dto.EndMonth))
                return BadRequest("Header gambar dan rentang bulan wajib diisi.");
            if (!DateTime.TryParseExact(dto.StartMonth, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out var startDate) || !DateTime.TryParseExact(dto.EndMonth, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out var endDate))
                return BadRequest("Format bulan tidak valid.");
            var effectiveEndDate = endDate.AddMonths(1).AddTicks(-1);
            try
            {
                byte[] headerImageBytes;
                using (var ms = new MemoryStream()) { await dto.HeaderImage.CopyToAsync(ms); headerImageBytes = ms.ToArray(); }

                var data = await _context.LaptopAssignments
                    .Include(la => la.Laptop)
                    .Where(la => la.AssignedDate >= startDate && la.AssignedDate <= effectiveEndDate)
                    .OrderByDescending(la => la.AssignedDate)
                    .Select(la => new LaptopAssignmentReportViewModel
                    {
                        LaptopName = la.Laptop.laptopName ?? "",
                        SerialNumber = la.Laptop.SerialNumber ?? "",
                        AssignedTo = la.AssignedTo ?? "",
                        AssignedDate = la.AssignedDate,
                        Department = la.Department ?? "",
                        Notes = la.Notes ?? ""
                    })
                    .ToListAsync();
                
                var document = new LaptopAssignmentReportDocument(data, headerImageBytes, startDate, endDate);
                var pdfBytes = document.GeneratePdf();
                return File(pdfBytes, "application/pdf", $"Laporan_Peminjaman_Laptop_Gudang ICT_{DateTime.Now:yyyyMMdd}.pdf");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal membuat Laporan Peminjaman Laptop.");
                return StatusCode(500, "Terjadi kesalahan server.");
            }
        }

        [HttpPost("reports/returns-pdf")]
        public async Task<IActionResult> DownloadReturnsReport([FromForm] ReportRequestDto dto)
        {
            if (dto.HeaderImage == null || string.IsNullOrEmpty(dto.StartMonth) || string.IsNullOrEmpty(dto.EndMonth))
                return BadRequest("Header gambar dan rentang bulan wajib diisi.");
            if (!DateTime.TryParseExact(dto.StartMonth, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out var startDate) || !DateTime.TryParseExact(dto.EndMonth, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out var endDate))
                return BadRequest("Format bulan tidak valid.");
            var effectiveEndDate = endDate.AddMonths(1).AddTicks(-1);
            try
            {
                byte[] headerImageBytes;
                using (var ms = new MemoryStream()) { await dto.HeaderImage.CopyToAsync(ms); headerImageBytes = ms.ToArray(); }
                
                var data = await _context.LaptopReturns
                    .Include(lr => lr.Laptop)
                    .Where(lr => lr.ReturnedDate >= startDate && lr.ReturnedDate <= effectiveEndDate)
                    .OrderByDescending(lr => lr.ReturnedDate)
                    .Select(lr => new LaptopReturnReportViewModel
                    {
                        LaptopName = lr.Laptop.laptopName ?? "",
                        SerialNumber = lr.Laptop.SerialNumber ?? "",
                        ReturnedBy = lr.AssignedTo ?? "",
                        ReturnDate = lr.ReturnedDate,
                        FinalCondition = lr.Condition ?? "",
                        Notes = lr.Notes ?? ""
                    })
                    .ToListAsync();
                
                var document = new LaptopReturnReportDocument(data, headerImageBytes, startDate, endDate);
                var pdfBytes = document.GeneratePdf();
                return File(pdfBytes, "application/pdf", $"Laporan_Pengembalian_Laptop_Gudang ICT_{DateTime.Now:yyyyMMdd}.pdf");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal membuat Laporan Pengembalian Laptop.");
                return StatusCode(500, "Terjadi kesalahan server.");
            }
        }

        private byte[]? GetImageBytes(string? photoUrl)
        {
            if (string.IsNullOrEmpty(photoUrl)) return null;
            try
            {
                var filePath = Path.Combine(_webHostEnvironment.WebRootPath, photoUrl.TrimStart('/'));
                if (System.IO.File.Exists(filePath))
                {
                    return System.IO.File.ReadAllBytes(filePath);
                }
                else
                {
                    _logger.LogWarning("Image file not found at path: {path}", filePath);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not read image file from path: {path}", photoUrl);
            }
            return null;
        }
    }
}