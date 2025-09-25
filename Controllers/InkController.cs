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

namespace WarehouseAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InkController : ControllerBase
    {
        private readonly WarehouseContext _context;
        private readonly ILogger<InkController> _logger;

        public InkController(WarehouseContext context, ILogger<InkController> logger)
        {
            _context = context;
            _logger = logger;
        }

        #region CRUD (Dengan Perubahan yang Diminta)

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var inks = await _context.InkCartridges
                .OrderBy(i => i.DisplayOrder)
                .ToListAsync();

            return Ok(inks);
        }

        [HttpPost]
        public async Task<IActionResult> AddOrUpdateInk([FromBody] InkCartridge dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Type) ||
                string.IsNullOrWhiteSpace(dto.Color) || string.IsNullOrWhiteSpace(dto.PrinterModel) ||
                dto.Quantity < 0) 
            {
                return BadRequest("Invalid input data. Make sure all fields are filled and quantity >= 0.");
            }

            var name = dto.Name.Trim();
            var type = dto.Type.Trim();
            var color = dto.Color.Trim();
            var printerModel = dto.PrinterModel.Trim();

            var existingInk = await _context.InkCartridges
                .FirstOrDefaultAsync(i =>
                    i.Name.ToLower() == name.ToLower() &&
                    i.Type.ToLower() == type.ToLower() &&
                    i.Color.ToLower() == color.ToLower() &&
                    i.PrinterModel.ToLower() == printerModel.ToLower()
                );

            if (existingInk != null)
            {
                existingInk.Quantity += dto.Quantity;
                _context.Update(existingInk);
                await _context.SaveChangesAsync();
                return Ok(new { message = $"Ink updated. Quantity now: {existingInk.Quantity}" });
            }
            else
            {
                var maxOrder = await _context.InkCartridges.MaxAsync(i => (int?)i.DisplayOrder) ?? 0;
                var newInk = new InkCartridge
                {
                    Name = name,
                    Type = type,
                    Color = color,
                    PrinterModel = printerModel,
                    Quantity = dto.Quantity,
                    DateAdded = dto.DateAdded != default ? dto.DateAdded : DateTime.UtcNow,
                    DisplayOrder = maxOrder + 1
                };
                _context.InkCartridges.Add(newInk);
                await _context.SaveChangesAsync();
                return Ok(new { message = "Ink added as new entry.", id = newInk.Id });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateInk(int id, [FromBody] InkCartridge updated)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var ink = await _context.InkCartridges.FindAsync(id);
            if (ink == null)
                return NotFound(new { message = $"Ink with ID {id} not found" });

            ink.Name = updated.Name.Trim();
            ink.Type = updated.Type.Trim();
            ink.Color = updated.Color.Trim();
            ink.Quantity = updated.Quantity;
            ink.PrinterModel = updated.PrinterModel.Trim();
            ink.DateAdded = updated.DateAdded;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Ink updated successfully", ink });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInk(int id)
        {
            var ink = await _context.InkCartridges.FindAsync(id);
            if (ink == null)
                return NotFound(new { message = $"Ink with ID {id} not found" });

            ink.Quantity = 0;


            await _context.SaveChangesAsync();

            return Ok(new { message = $"Stock for {ink.Name} has been reset to 0." });
        }

        [HttpPost("request")]
        public async Task<IActionResult> RequestInk([FromBody] InkRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (dto.Items == null || dto.Items.Count == 0)
                return BadRequest("No ink items provided.");

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                foreach (var item in dto.Items)
                {
                    var ink = await _context.InkCartridges.FindAsync(item.InkId);
                    if (ink == null)
                        throw new KeyNotFoundException($"Ink with ID {item.InkId} not found");

                    if (ink.Quantity < item.Quantity)
                        throw new InvalidOperationException($"Not enough stock for {ink.Name}");

                    ink.Quantity -= item.Quantity;

                    var log = new InkRequest
                    {
                        InkCartridgeId = ink.Id,
                        Quantity = item.Quantity,
                        RequestedBy = dto.RequestedBy.Trim(),
                        Department = dto.Department.Trim(),
                        PrinterModel = dto.PrinterModel.Trim(),
                        Notes = dto.Notes?.Trim() ?? "",
                        RequestedDate = dto.RequestedDate
                    };
                    _context.InkRequests.Add(log);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { message = "Ink request processed successfully." });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error processing ink request.");
                return StatusCode(500, new { message = ex.Message });
            }
        }

        #endregion

        #region Reports
        [HttpPost("reports/ink-pdf")]
        public async Task<IActionResult> DownloadInkReport([FromForm] ReportRequestDto dto)
        {
            if (dto.HeaderImage == null || dto.HeaderImage.Length == 0 || string.IsNullOrEmpty(dto.StartMonth) || string.IsNullOrEmpty(dto.EndMonth))
                return BadRequest("Header gambar, bulan mulai, dan bulan selesai wajib diisi.");

            if (!DateTime.TryParseExact(dto.StartMonth, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out var startDate) ||
                !DateTime.TryParseExact(dto.EndMonth, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out var endDate))
                return BadRequest("Format bulan tidak valid. Gunakan 'YYYY-MM'.");

            try
            {
                byte[] headerImageBytes;
                using (var ms = new MemoryStream())
                {
                    await dto.HeaderImage.CopyToAsync(ms);
                    headerImageBytes = ms.ToArray();
                }

                var allInks = await _context.InkCartridges.AsNoTracking().OrderBy(i => i.DisplayOrder).ToListAsync();
                var allRequests = await _context.InkRequests.AsNoTracking().ToListAsync();

                var reportData = new List<InkReportRowViewModel>();
                var inksGroupedByName = allInks.GroupBy(i => i.Name);

                foreach (var inkGroup in inksGroupedByName)
                {
                    var inkName = inkGroup.Key;
                    var inkIdsInGroup = inkGroup.Select(i => i.Id).ToHashSet();

                    var lifeStartDate = inkGroup.Min(i => i.DateAdded);
                    var lifeStartMonth = new DateTime(lifeStartDate.Year, lifeStartDate.Month, 1, 0, 0, 0, DateTimeKind.Utc);

                    var currentStock = inkGroup.Sum(i => i.Quantity);
                    var totalUsageEver = allRequests
                        .Where(r => inkIdsInGroup.Contains(r.InkCartridgeId))
                        .Sum(r => r.Quantity);
                    var grandTotalEverAdded = currentStock + totalUsageEver;

                    var viewModel = new InkReportRowViewModel { Name = inkName };

                    for (var month = startDate; month <= endDate; month = month.AddMonths(1))
                    {
                        var startOfMonth = new DateTime(month.Year, month.Month, 1, 0, 0, 0, DateTimeKind.Utc);
                        var endOfMonth = startOfMonth.AddMonths(1).AddTicks(-1);

                        if (startOfMonth < lifeStartMonth)
                        {
                            viewModel.MonthlyData[startOfMonth] = (0, 0);
                            continue;
                        }

                        var usageBeforeThisMonth = allRequests
                            .Where(r => inkIdsInGroup.Contains(r.InkCartridgeId) && r.RequestedDate < startOfMonth)
                            .Sum(r => r.Quantity);

                        var openingStock = grandTotalEverAdded - usageBeforeThisMonth;

                        var usageThisMonth = allRequests
                            .Where(r => inkIdsInGroup.Contains(r.InkCartridgeId) &&
                                        r.RequestedDate >= startOfMonth &&
                                        r.RequestedDate <= endOfMonth)
                            .Sum(r => r.Quantity);

                        viewModel.MonthlyData[startOfMonth] = (openingStock, usageThisMonth);
                    }

                    reportData.Add(viewModel);
                }

                var currentStockData = allInks
                    .Where(i => !string.IsNullOrEmpty(i.PrinterModel))
                    .GroupBy(i => i.PrinterModel)
                    .ToDictionary(
                        g => $"Stok terkini tipe {g.Key}",
                        g => g.GroupBy(i => i.Color)
                              .Select(colorGroup => new CurrentInkStockViewModel
                              {
                                  Name = colorGroup.Key,
                                  CurrentStock = colorGroup.Sum(i => i.Quantity)
                              }).ToList()
                    );

                var document = new InkReportDocument(reportData, currentStockData, headerImageBytes, startDate, endDate);
                var pdfBytes = document.GeneratePdf();
                var fileName = $"Laporan_Tinta_Gudang ICT_{DateTime.Now:yyyyMMdd}.pdf";
                return File(pdfBytes, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal membuat laporan PDF untuk Tinta.");
                return StatusCode(500, "Terjadi kesalahan server saat membuat laporan PDF.");
            }
        }

        [HttpPost("reports/ink-requests-pdf")]
        public async Task<IActionResult> DownloadInkRequestsReport([FromForm] ReportRequestDto dto)
        {
            if (dto.HeaderImage == null || dto.HeaderImage.Length == 0 || dto.StartDate == null || dto.EndDate == null)
                return BadRequest("Header gambar, tanggal mulai, dan tanggal selesai wajib diisi.");

            try
            {
                byte[] headerImageBytes;
                using (var ms = new MemoryStream())
                {
                    await dto.HeaderImage.CopyToAsync(ms);
                    headerImageBytes = ms.ToArray();
                }

                var startDateUtc = dto.StartDate.Value.ToUniversalTime();
                var endDateUtc = dto.EndDate.Value.ToUniversalTime().Date.AddDays(1).AddTicks(-1);

                var data = await _context.InkRequests
                    .AsNoTracking()
                    .Where(r => r.RequestedDate >= startDateUtc && r.RequestedDate <= endDateUtc)
                    .OrderByDescending(r => r.RequestedDate)
                    .Select(r => new InkRequestReportViewModel
                    {
                        InkName = r.InkCartridge.Name,
                        Quantity = r.Quantity,
                        RequestedBy = r.RequestedBy,
                        RequestedDate = r.RequestedDate,
                        Department = r.Department
                    })
                    .ToListAsync();

                var document = new InkRequestReportDocument(data, headerImageBytes, dto.StartDate.Value, dto.EndDate.Value);
                var pdfBytes = document.GeneratePdf();
                var fileName = $"Laporan_Permintaan_Tinta_Gudang ICT_{DateTime.Now:yyyyMMdd}.pdf";
                return File(pdfBytes, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal membuat laporan PDF untuk Permintaan Tinta.");
                return StatusCode(500, "Terjadi kesalahan server saat membuat laporan PDF.");
            }
        }

        #endregion
    }
}
