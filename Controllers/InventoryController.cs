using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WarehouseAPI.Data;
using WarehouseAPI.Dtos;
using WarehouseAPI.Models;
using WarehouseAPI.Reports;
using WarehouseAPI.ViewModels;
using QuestPDF.Fluent;
using System.Globalization;

namespace WarehouseAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryController : ControllerBase
    {
        private readonly WarehouseContext _context;
        private readonly ILogger<InventoryController> _logger;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public InventoryController(WarehouseContext context, ILogger<InventoryController> logger, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _logger = logger;
            _webHostEnvironment = webHostEnvironment;
        }

        #region CRUD and Other Endpoints
        [HttpGet]
        public async Task<IActionResult> GetAllInventory()
        {
            try
            {
                var items = await _context.InventoryItems
                    .Where(i => i.Quantity > 0)
                    .OrderBy(i => i.Name).ThenBy(i => i.Id)
                    .Select(i => new InventoryReadDto
                    {
                        Id = i.Id, Name = i.Name, Category = i.Category, Quantity = i.Quantity, Ownership = i.Ownership,
                        Condition = i.Condition, Location = i.Location, PhotoUrl = i.PhotoUrl, Description = i.Description,
                        DateAdded = i.DateAdded
                    }).ToListAsync();
                return Ok(items);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all inventory items.");
                return StatusCode(500, "An internal server error occurred.");
            }
        }
        
        [HttpGet("requested")]
        public async Task<IActionResult> GetRequestedInventory()
        {
            try
            {
                var activeRequests = await _context.InventoryRequestItems
                    .Where(ri => ri.IsActive)
                    .Select(ri => new
                    {
                        AssignmentId = ri.Id,
                        InventoryId = ri.InventoryId,
                        Name = ri.InventoryItem != null ? ri.InventoryItem.Name : "N/A",
                        Category = ri.InventoryItem != null ? ri.InventoryItem.Category : "N/A",
                        Quantity = ri.Quantity,
                        AssignedTo = ri.Request != null ? ri.Request.RequestedBy : "N/A"
                    })
                    .ToListAsync();
                return Ok(activeRequests);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching requested items.");
                return StatusCode(500, "An internal server error occurred.");
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddOrUpdateInventory([FromForm] InventoryCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                var existingItem = await _context.InventoryItems.FirstOrDefaultAsync(i =>
                    i.Name.ToLower() == dto.Name.ToLower() &&
                    i.Category.ToLower() == dto.Category.ToLower() &&
                    i.Ownership.ToLower() == (dto.Ownership ?? "").ToLower() &&
                    i.Condition.ToLower() == (dto.Condition ?? "").ToLower());

                if (existingItem != null)
                {
                    existingItem.Quantity += dto.Quantity;
                    await _context.SaveChangesAsync();
                    return Ok(new { message = "Inventory quantity updated successfully!", id = existingItem.Id });
                }

                var newItem = new InventoryItem
                {
                    Name = dto.Name,
                    Category = dto.Category,
                    Quantity = dto.Quantity,
                    Ownership = dto.Ownership ?? "",
                    Condition = dto.Condition ?? "",
                    Location = dto.Location ?? "",
                    Description = dto.Description ?? "",
                    DateAdded = dto.DateAdded ?? DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow
                };

                if (dto.Photo != null)
                {
                    newItem.PhotoUrl = await SaveFile(dto.Photo, "inventory");
                }

                await _context.InventoryItems.AddAsync(newItem);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetAllInventory), new { id = newItem.Id }, newItem);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in AddOrUpdateInventory: {ErrorMessage}", ex.Message);
                return StatusCode(500, "An internal server error occurred.");
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateInventoryItem(int id, [FromForm] InventoryUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var inventoryItem = await _context.InventoryItems.FindAsync(id);

            if (inventoryItem == null)
            {
                return NotFound($"Inventory item with ID {id} not found.");
            }

            inventoryItem.Name = dto.Name ?? inventoryItem.Name;
            inventoryItem.Category = dto.Category ?? inventoryItem.Category;
            inventoryItem.Quantity = dto.Quantity;
            inventoryItem.Ownership = dto.Ownership ?? inventoryItem.Ownership;
            inventoryItem.Condition = dto.Condition ?? inventoryItem.Condition;
            inventoryItem.Location = dto.Location ?? inventoryItem.Location;
            inventoryItem.Description = dto.Description ?? inventoryItem.Description;
            inventoryItem.DateAdded = dto.DateAdded ?? inventoryItem.DateAdded;

            if (dto.Photo != null)
            {
                if (!string.IsNullOrEmpty(inventoryItem.PhotoUrl))
                {
                    var oldPath = Path.Combine(_webHostEnvironment.WebRootPath, inventoryItem.PhotoUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }
                inventoryItem.PhotoUrl = await SaveFile(dto.Photo, "inventory");
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.InventoryItems.Any(e => e.Id == id)) { return NotFound(); } else { throw; }
            }
            
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteInventory(int id)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var itemToDelete = await _context.InventoryItems.FindAsync(id);
                if (itemToDelete == null) { return NotFound(new { message = $"Item with id {id} not found" }); }
                var relatedRequestItems = _context.InventoryRequestItems.Where(ri => ri.InventoryId == id);
                _context.InventoryRequestItems.RemoveRange(relatedRequestItems);
                var relatedReturnLogs = _context.InventoryReturns.Where(rr => rr.InventoryItemId == id);
                _context.InventoryReturns.RemoveRange(relatedReturnLogs);
                _context.InventoryItems.Remove(itemToDelete);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return Ok(new { message = $"Item with id {id} and all related logs deleted successfully." });
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { message = "An error occurred during deletion." });
            }
        }
        
        [HttpPost("request")]
        public async Task<IActionResult> RequestInventory([FromBody] InventoryRequestDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var requestLogHeader = new InventoryRequest
                {
                    RequestedBy = dto.RequestedBy, RequestedDate = dto.RequestedDate,
                    Department = dto.Department, Notes = dto.Notes ?? ""
                };
                await _context.InventoryRequests.AddAsync(requestLogHeader);
                await _context.SaveChangesAsync();

                foreach (var itemDto in dto.Items)
                {
                    var masterItem = await _context.InventoryItems.FindAsync(itemDto.InventoryId);
                    if (masterItem == null) throw new KeyNotFoundException($"Item with ID {itemDto.InventoryId} not found.");
                    if (masterItem.Quantity < itemDto.Quantity) throw new InvalidOperationException($"Not enough stock for '{masterItem.Name}'.");
                    masterItem.Quantity -= itemDto.Quantity;
                    var requestLogDetail = new InventoryRequestItem
                    {
                        InventoryRequestId = requestLogHeader.Id,
                        InventoryId = masterItem.Id,
                        Quantity = itemDto.Quantity,
                        IsActive = true
                    };
                    await _context.InventoryRequestItems.AddAsync(requestLogDetail);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { message = "Request processed successfully!" });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error processing inventory request: {ErrorMessage}", ex.Message);
                return StatusCode(500, new { message = ex.Message });
            }
        }
        
        [HttpPost("return")]
        public async Task<IActionResult> ReturnRequestedInventory([FromBody] InventoryReturnDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var activeRequestLog = await _context.InventoryRequestItems
                    .Include(i => i.InventoryItem)
                    .FirstOrDefaultAsync(ri => ri.Id == dto.InventoryRequestItemId && ri.IsActive);

                if (activeRequestLog == null)
                    return BadRequest(new { message = $"No active request found for item with assignment ID {dto.InventoryRequestItemId} to return." });
                
                if (activeRequestLog.InventoryItem == null)
                     throw new KeyNotFoundException($"Master item is missing, data is inconsistent for assignment ID {dto.InventoryRequestItemId}.");

                activeRequestLog.IsActive = false;

                 var masterItemToReturnTo = await _context.InventoryItems.FirstOrDefaultAsync(i =>
                    i.Name == activeRequestLog.InventoryItem.Name &&
                    i.Category == activeRequestLog.InventoryItem.Category &&
                    i.Ownership == activeRequestLog.InventoryItem.Ownership &&
                    i.Condition == dto.Condition
                );

                if (masterItemToReturnTo != null)
                {
                    masterItemToReturnTo.Quantity += dto.QuantityToReturn;
                }
                else
                {
                    masterItemToReturnTo = new InventoryItem
                    {
                        Name = activeRequestLog.InventoryItem.Name,
                        Category = activeRequestLog.InventoryItem.Category,
                        Ownership = activeRequestLog.InventoryItem.Ownership,
                        Location = activeRequestLog.InventoryItem.Location,
                        Description = activeRequestLog.InventoryItem.Description,
                        PhotoUrl = activeRequestLog.InventoryItem.PhotoUrl,
                        Condition = dto.Condition,
                        Quantity = dto.QuantityToReturn,
                        DateAdded = DateTime.UtcNow,
                        CreatedAt = DateTime.UtcNow
                    };
                    await _context.InventoryItems.AddAsync(masterItemToReturnTo);
                    await _context.SaveChangesAsync();
                }

                var user = await _context.Users.FindAsync(dto.ReturnedById);
                var returnLog = new InventoryReturn
                {
                    InventoryItemId = masterItemToReturnTo.Id,
                    Quantity = dto.QuantityToReturn,
                    ReturnedBy = user?.Username ?? $"User_ID_{dto.ReturnedById}",
                    Department = dto.Department ?? "",
                    Condition = dto.Condition,
                    Notes = dto.Notes ?? "",
                    ReturnedDate = dto.ReturnedDate ?? DateTime.UtcNow
                };
                await _context.InventoryReturns.AddAsync(returnLog);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { message = "Return processed successfully!" });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error processing inventory return: {ErrorMessage}", ex.Message);
                return StatusCode(500, new { message = "An internal server error occurred." });
            }
        }

        [HttpPost("manual-return")]
        public async Task<IActionResult> ManualReturn([FromForm] InventoryManualReturnDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var inventoryItem = await _context.InventoryItems.FirstOrDefaultAsync(i =>
                    i.Name.ToLower() == dto.ItemName.ToLower() &&
                    i.Category.ToLower() == dto.Category.ToLower() &&
                    i.Condition.ToLower() == dto.Condition.ToLower() &&
                    i.Ownership.ToLower() == (dto.Ownership ?? "").ToLower()
                );

                if (inventoryItem != null)
                {
                    inventoryItem.Quantity += dto.Quantity;
                }
                else
                {
                    inventoryItem = new InventoryItem
                    {
                        Name = dto.ItemName,
                        Category = dto.Category,
                        Condition = dto.Condition,
                        Quantity = dto.Quantity,
                        Ownership = dto.Ownership ?? "",
                        Location = dto.Location ?? "",
                        Description = dto.Description ?? "",
                        DateAdded = DateTime.UtcNow,
                        CreatedAt = DateTime.UtcNow
                    };
                    
                    if (dto.Photo != null)
                    {
                        inventoryItem.PhotoUrl = await SaveFile(dto.Photo, "inventory");
                    }
                    await _context.InventoryItems.AddAsync(inventoryItem);
                }
                
                await _context.SaveChangesAsync();

                var returnLog = new InventoryReturn
                {
                    InventoryItemId = inventoryItem.Id,
                    Quantity = dto.Quantity,
                    ReturnedBy = dto.ReturnedBy,
                    Department = dto.Department,
                    Condition = dto.Condition,
                    Notes = dto.Description ?? "",
                    ReturnedDate = dto.ReturnedDate
                };
                await _context.InventoryReturns.AddAsync(returnLog);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { message = "Manual return processed successfully!" });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error processing manual inventory return: {ErrorMessage}", ex.Message);
                return StatusCode(500, new { message = "An internal server error occurred during manual return." });
            }
        }
        #endregion

        #region Helper Methods
        private async Task<string> SaveFile(IFormFile file, string subfolder)
        {
            var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", subfolder);
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            return $"/uploads/{subfolder}/{uniqueFileName}";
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
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not read image file from path: {path}", photoUrl);
            }
            return null;
        }
        #endregion

        #region Reports
        [HttpPost("reports/items-pdf")]
        public async Task<IActionResult> DownloadItemsReport([FromForm] ReportRequestDto dto)
        {
            if (dto.HeaderImage == null || dto.StartDate == null || dto.EndDate == null) 
                return BadRequest("Header image, start date, and end date are required.");

            try
            {
                var startDate = dto.StartDate.Value;
                var endDate = dto.EndDate.Value;

                byte[] headerImageBytes;
                using (var ms = new MemoryStream()) { await dto.HeaderImage.CopyToAsync(ms); headerImageBytes = ms.ToArray(); }

                var allItems = await _context.InventoryItems.ToListAsync();
                var allRequests = await _context.InventoryRequestItems.Include(x => x.Request).ToListAsync();
                var allReturns = await _context.InventoryReturns.ToListAsync();

                var reportData = new List<InventoryReportRowViewModel>();
                var monthHeaders = GetMonthRange(startDate, endDate);
                var movements = new List<(int ItemId, DateTime Date, int Quantity)>();
                
                foreach(var item in allItems)
                {
                    movements.Add((item.Id, item.DateAdded, item.Quantity));
                }
                foreach(var ret in allReturns)
                {
                    movements.Add((ret.InventoryItemId, ret.ReturnedDate, ret.Quantity));
                }
                foreach(var req in allRequests.Where(r => r.Request != null))
                {
                    movements.Add((req.InventoryId, req.Request!.RequestedDate, -req.Quantity));
                }

                foreach(var item in allItems)
                {
                    var itemMovements = movements.Where(m => m.ItemId == item.Id).ToList();
                    int initialStock = itemMovements.Where(m => m.Date < startDate).Sum(m => m.Quantity);
                    var row = new InventoryReportRowViewModel
                    {
                        Name = item.Name,
                        Ownership = item.Ownership,
                        Location = item.Location,
                        PhotoUrl = item.PhotoUrl,
                        DocumentationImage = GetImageBytes(item.PhotoUrl),
                        MonthlyCounts = new Dictionary<DateTime, int>()
                    };
                    int currentStock = initialStock;
                    bool hasActivityInPeriod = false;

                    foreach (var month in monthHeaders)
                    {
                        var firstDayOfMonth = month;
                        var lastDayOfMonth = month.AddMonths(1).AddDays(-1);
                        int monthlyChange = itemMovements
                            .Where(m => m.Date >= firstDayOfMonth && m.Date <= lastDayOfMonth)
                            .Sum(m => m.Quantity);
                        if(monthlyChange != 0) hasActivityInPeriod = true;
                        currentStock += monthlyChange;
                        row.MonthlyCounts[month] = currentStock;
                    }
                    if (initialStock > 0 || hasActivityInPeriod)
                    {
                        reportData.Add(row);
                    }
                }
                var document = new InventoryReportDocument(reportData, headerImageBytes, startDate, endDate);
                var pdfBytes = document.GeneratePdf();
                var fileName = $"Laporan_Stok_Inventaris_{DateTime.Now:yyyyMMdd}.pdf";
                return File(pdfBytes, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create Inventory Stock Report.");
                return StatusCode(500, "An internal server error occurred.");
            }
        }

        private List<DateTime> GetMonthRange(DateTime startDate, DateTime endDate)
        {
            var months = new List<DateTime>();
            var currentDate = new DateTime(startDate.Year, startDate.Month, 1);
            while (currentDate <= endDate)
            {
                months.Add(currentDate);
                currentDate = currentDate.AddMonths(1);
            }
            return months;
        }

        [HttpPost("reports/requests-pdf")]
        public async Task<IActionResult> DownloadRequestsReport([FromForm] ReportRequestDto dto)
        {
            if (dto.HeaderImage == null || dto.StartDate == null || dto.EndDate == null)
                return BadRequest("Header image, start date, and end date are required.");

            try
            {
                byte[] headerImageBytes;
                using (var ms = new MemoryStream()) { await dto.HeaderImage.CopyToAsync(ms); headerImageBytes = ms.ToArray(); }

                var requestsData = await _context.InventoryRequestItems
                    .Include(ri => ri.InventoryItem)
                    .Include(ri => ri.Request)
                    .Where(ri => ri.Request != null && ri.Request.RequestedDate >= dto.StartDate && ri.Request.RequestedDate <= dto.EndDate)
                    .OrderByDescending(ri => ri.Request!.RequestedDate)
                    .Select(ri => new InventoryRequestReportViewModel
                    {
                        ItemName = ri.InventoryItem != null ? ri.InventoryItem.Name ?? "N/A" : "N/A",
                        Quantity = ri.Quantity,
                        RequestedBy = ri.Request != null ? ri.Request.RequestedBy ?? "N/A" : "N/A",
                        Department = ri.Request != null ? ri.Request.Department ?? "N/A" : "N/A",
                        RequestedDate = ri.Request != null ? ri.Request.RequestedDate : default,
                        Notes = ri.Request != null ? ri.Request.Notes ?? "" : ""
                    })
                    .ToListAsync();
                
                var document = new InventoryRequestReportDocument(requestsData, headerImageBytes, dto.StartDate.Value, dto.EndDate.Value);
                var pdfBytes = document.GeneratePdf();
                var fileName = $"Laporan_Permintaan_Inventaris_{DateTime.Now:yyyyMMdd}.pdf";
                return File(pdfBytes, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create Inventory Requests Report.");
                return StatusCode(500, "An internal server error occurred.");
            }
        }
        
        [HttpPost("reports/returns-pdf")]
        public async Task<IActionResult> DownloadReturnsReport([FromForm] ReportRequestDto dto)
        {
            if (dto.HeaderImage == null || dto.StartDate == null || dto.EndDate == null)
                return BadRequest("Header image, start date, and end date are required.");
            
            try
            {
                byte[] headerImageBytes;
                using (var ms = new MemoryStream()) { await dto.HeaderImage.CopyToAsync(ms); headerImageBytes = ms.ToArray(); }
                
                var returnsData = await _context.InventoryReturns
                    .Include(ir => ir.InventoryItem)
                    .Where(ir => ir.ReturnedDate >= dto.StartDate && ir.ReturnedDate <= dto.EndDate)
                    .OrderByDescending(ir => ir.ReturnedDate)
                    .Select(ir => new InventoryReturnReportViewModel
                    {
                        ItemName = ir.InventoryItem != null ? ir.InventoryItem.Name ?? "N/A" : "N/A",
                        Quantity = ir.Quantity,
                        ReturnedBy = ir.ReturnedBy ?? "N/A",
                        Department = ir.Department ?? "N/A",
                        ReturnedDate = ir.ReturnedDate,
                        Condition = ir.Condition ?? "N/A",
                        Notes = ir.Notes ?? ""
                    })
                    .ToListAsync();
                
                var document = new InventoryReturnReportDocument(returnsData, headerImageBytes, dto.StartDate.Value, dto.EndDate.Value);
                var pdfBytes = document.GeneratePdf();
                var fileName = $"Laporan_Pengembalian_Inventaris_{DateTime.Now:yyyyMMdd}.pdf";
                return File(pdfBytes, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create Inventory Returns Report.");
                return StatusCode(500, "An internal server error occurred.");
            }
        }
        #endregion
    }
}