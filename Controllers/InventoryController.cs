using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WarehouseAPI.Data;
using WarehouseAPI.Models;
using WarehouseAPI.Dtos;

namespace WarehouseAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryController : ControllerBase
    {
        private readonly WarehouseContext _context;

        public InventoryController(WarehouseContext context)
        {
            _context = context;
        }

        // GET all inventory
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _context.InventoryItems
                .OrderBy(i => i.Id)
                .ToListAsync();

            var result = items.Select(i => new InventoryReadDto
            {
                Id = i.Id,
                Name = i.Name,
                Category = i.Category,
                Ownership = i.Ownership,
                Quantity = i.Quantity,
                Condition = i.Condition,
                Location = i.Location,
                PhotoUrl = i.PhotoUrl,
                Description = i.Description
            }).ToList();

            return Ok(result);
        }

        // POST /api/inventory → add or update inventory
        [HttpPost]
        public async Task<IActionResult> AddInventory([FromBody] InventoryReadDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(dto.Name) || dto.Quantity <= 0)
                return BadRequest("Invalid input data.");

            // cek jika sudah ada → update quantity
            var existingItem = await _context.InventoryItems.FirstOrDefaultAsync(i =>
                i.Name.ToLower() == dto.Name.ToLower() &&
                i.Category.ToLower() == dto.Category.ToLower() &&
                i.Ownership.ToLower() == dto.Ownership.ToLower() &&
                i.Condition.ToLower() == dto.Condition.ToLower()); // Location dihapus dari kondisi

            if (existingItem != null)
            {
                existingItem.Quantity += dto.Quantity;
                await _context.SaveChangesAsync();
                return Ok(new { message = "Inventory quantity updated successfully!", id = existingItem.Id });
            }

            // belum ada → buat baru
            var newItem = new InventoryItem
            {
                Name = dto.Name,
                Category = dto.Category,
                Quantity = dto.Quantity,
                Ownership = dto.Ownership,
                Condition = dto.Condition,
                Location = dto.Location,
                PhotoUrl = dto.PhotoUrl,
                Description = dto.Description,
                DateAdded = DateTime.UtcNow
            };

            _context.InventoryItems.Add(newItem);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Inventory item added successfully!", id = newItem.Id });
        }

        // POST /api/inventory/request
        [HttpPost("request")]
        public async Task<IActionResult> RequestInventory([FromBody] InventoryRequestDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var request = new InventoryRequest
            {
                RequestedBy = dto.RequestedBy,
                RequestedDate = dto.RequestedDate,
                Department = dto.Department,
                Notes = dto.Notes
            };

            foreach (var item in dto.Items)
            {
                var inventoryItem = await _context.InventoryItems.FindAsync(item.InventoryId);
                if (inventoryItem == null)
                    return BadRequest($"Inventory item with ID {item.InventoryId} not found");

                if (inventoryItem.Quantity < item.Quantity)
                    return BadRequest($"Not enough stock for item {inventoryItem.Name}");

                inventoryItem.Quantity -= item.Quantity;

                var requestItem = new InventoryRequestItem
                {
                    InventoryId = item.InventoryId,
                    Quantity = item.Quantity
                };

                request.Items.Add(requestItem);
            }

            _context.InventoryRequests.Add(request);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Request processed & saved successfully!" });
        }

        // POST /api/inventory/return
        [HttpPost("return")]
        public async Task<IActionResult> ReturnInventory([FromBody] InventoryReturnDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Category) || dto.Quantity <= 0)
                return BadRequest("Invalid input data.");

            var existingItem = await _context.InventoryItems.FirstOrDefaultAsync(i =>
                i.Name.ToLower() == dto.Name.ToLower() &&
                i.Category.ToLower() == dto.Category.ToLower() &&
                i.Condition.ToLower() == dto.Condition.ToLower() &&
                i.Ownership.ToLower() == dto.Ownership.ToLower() &&
                i.Location.ToLower() == dto.Location.ToLower());

            int inventoryItemId;

            if (existingItem != null)
            {
                existingItem.Quantity += dto.Quantity;
                inventoryItemId = existingItem.Id;
            }
            else
            {
                var newItem = new InventoryItem
                {
                    Name = dto.Name,
                    Category = dto.Category,
                    Quantity = dto.Quantity,
                    Ownership = dto.Ownership,
                    Condition = dto.Condition,
                    Location = dto.Location,
                    PhotoUrl = dto.PhotoUrl,
                    Description = dto.Description,
                    DateAdded = DateTime.UtcNow
                };

                _context.InventoryItems.Add(newItem);
                await _context.SaveChangesAsync();

                inventoryItemId = newItem.Id;
            }

            var returnLog = new InventoryReturn
            {
                InventoryItemId = inventoryItemId,
                Quantity = dto.Quantity,
                ReturnedBy = dto.ReturnedBy,
                Department = dto.Department,
                Condition = dto.Condition,
                Notes = dto.Description,
                ReturnedDate = dto.ReturnedDate != default ? dto.ReturnedDate : DateTime.UtcNow
            };

            _context.InventoryReturns.Add(returnLog);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Return processed & logged successfully" });
        }

        // DELETE /api/inventory/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.InventoryItems.FindAsync(id);
            if (item == null)
                return NotFound(new { message = $"Item with id {id} not found" });

            // hanya hapus inventory item, biarkan log tetap ada
            _context.InventoryItems.Remove(item);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Item with id {id} deleted successfully." });
        }
    }
}
