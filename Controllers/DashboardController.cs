using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WarehouseAPI.Data;
using WarehouseAPI.Reports;
using WarehouseAPI.ViewModels;

namespace WarehouseAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly WarehouseContext _context;
        private readonly ILogger<DashboardController> _logger;

        public DashboardController(WarehouseContext context, ILogger<DashboardController> logger)
        {
            _context = context;
            _logger = logger;
            QuestPDF.Settings.License = LicenseType.Community;
        }

        private async Task<List<ActivityViewModel>> GetAllActivities(int? take = null)
        {
            var allActivities = new List<ActivityViewModel>();

            try
            {
                var inventoryAdditions = await _context.InventoryItems.Select(i => new ActivityViewModel { Type = "Inventory", Title = "Inventory Added", Details = $"{i.Name} (Qty: {i.Quantity})", Timestamp = i.DateAdded }).ToListAsync();
                var inventoryRequests = await _context.InventoryRequestItems.Include(iri => iri.Request).Include(iri => iri.InventoryItem).Where(iri => iri.Request != null && iri.InventoryItem != null).Select(iri => new ActivityViewModel { Type = "Inventory", Title = "Inventory Requested", Details = $"Item: {iri.InventoryItem!.Name} (Qty: {iri.Quantity}) by {iri.Request!.RequestedBy}", Timestamp = iri.Request!.RequestedDate }).ToListAsync();
                var inventoryReturns = await _context.InventoryReturns.Include(ir => ir.InventoryItem).Where(ir => ir.InventoryItem != null).Select(ir => new ActivityViewModel { Type = "Inventory", Title = "Inventory Returned", Details = $"Item: {ir.InventoryItem!.Name} (Qty: {ir.Quantity}) by {ir.ReturnedBy}", Timestamp = ir.ReturnedDate }).ToListAsync();
                var inkAdditions = await _context.InkCartridges.Select(i => new ActivityViewModel { Type = "Ink", Title = "Ink Added", Details = $"{i.Name} {i.Color} (Qty: {i.Quantity})", Timestamp = i.DateAdded }).ToListAsync();
                var inkRequests = await _context.InkRequests.Include(ir => ir.InkCartridge).Where(ir => ir.InkCartridge != null).Select(ir => new ActivityViewModel { Type = "Ink", Title = "Ink Requested", Details = $"Ink: {ir.InkCartridge!.Name} (Qty: {ir.Quantity}) by {ir.RequestedBy}", Timestamp = ir.RequestedDate }).ToListAsync();
                var laptopAdditions = await _context.Laptops.Select(l => new ActivityViewModel { Type = "Laptop", Title = "Laptop Added", Details = $"{l.Brand} {l.laptopName}", Timestamp = l.PurchaseDate }).ToListAsync();
                var laptopAssignments = await _context.LaptopAssignments.Include(a => a.Laptop).Select(a => new ActivityViewModel { Type = "Laptop", Title = "Laptop Assigned", Details = a.Laptop != null ? $"{a.Laptop.laptopName} to {a.AssignedTo}" : "Assignment Log", Timestamp = a.AssignedDate }).ToListAsync();
                var laptopReturns = await _context.LaptopReturns.Include(r => r.Laptop).Select(r => new ActivityViewModel { Type = "Laptop", Title = "Laptop Returned", Details = r.Laptop != null ? $"{r.Laptop.laptopName} was returned" : "Return Log", Timestamp = r.ReturnedDate }).ToListAsync();

                allActivities.AddRange(inventoryAdditions);
                allActivities.AddRange(inventoryRequests);
                allActivities.AddRange(inventoryReturns);
                allActivities.AddRange(inkAdditions);
                allActivities.AddRange(inkRequests);
                allActivities.AddRange(laptopAdditions);
                allActivities.AddRange(laptopAssignments);
                allActivities.AddRange(laptopReturns);
                
                var sortedActivities = allActivities.OrderByDescending(act => act.Timestamp).AsQueryable();

                if (take.HasValue)
                {
                    return sortedActivities.Take(take.Value).ToList();
                }

                return sortedActivities.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching activities.");
                return new List<ActivityViewModel>();
            }
        }

        [HttpGet("stats")]
        public async Task<IActionResult> GetDashboardStats()
        {
            try
            {
                var totalInventoryItems = await _context.InventoryItems.SumAsync(i => i.Quantity);
                var totalInkCartridges = await _context.InkCartridges.SumAsync(i => i.Quantity);
                var totalLaptops = await _context.Laptops.CountAsync();
                var recentActivities = await GetAllActivities(5);


                const int lowStockThreshold = 5; 
                var lowStockInventory = await _context.InventoryItems
                    .Where(i => i.Quantity < lowStockThreshold && i.Quantity > 0)
                    .Select(i => new LowStockItemViewModel { Id = i.Id, Name = i.Name, Quantity = i.Quantity, Type = "Inventory" })
                    .ToListAsync();
                
                var lowStockInk = await _context.InkCartridges
                    .Where(i => i.Quantity < lowStockThreshold && i.Quantity > 0)
                    .Select(i => new LowStockItemViewModel { Id = i.Id, Name = i.Name, Quantity = i.Quantity, Type = "Ink" })
                    .ToListAsync();

                var lowStockItems = lowStockInventory.Concat(lowStockInk).ToList();

                var assetDistribution = new List<AssetDistributionViewModel>
                {
                    new AssetDistributionViewModel { AssetType = "Inventory Items", Count = totalInventoryItems },
                    new AssetDistributionViewModel { AssetType = "Ink Cartridges", Count = totalInkCartridges },
                    new AssetDistributionViewModel { AssetType = "Laptops", Count = totalLaptops }
                };

                var stats = new {
                    TotalInventoryItems = totalInventoryItems,
                    TotalInkCartridges = totalInkCartridges,
                    TotalLaptops = totalLaptops,
                    RecentActivities = recentActivities,
                    LowStockItems = lowStockItems,             
                    AssetDistribution = assetDistribution      
                };
                
                return Ok(stats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "A critical error occurred in GetDashboardStats.");
                return StatusCode(500, new { message = "An internal server error occurred." });
            }
        }

        [HttpGet("download-report")]
        public async Task<IActionResult> DownloadActivityReport()
        {
            try
            {
                var activities = await GetAllActivities(100);
                var document = new RecentActivityDocument(activities);
                var pdfBytes = document.GeneratePdf();
                var fileName = $"Activity_Report_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                
                return File(pdfBytes, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate activity PDF report.");
                return StatusCode(500, "An error occurred while generating the PDF report.");
            }
        }
    }
}