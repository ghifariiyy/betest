using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WarehouseAPI.Data;
using WarehouseAPI.Models;
using WarehouseAPI.Dtos;

namespace WarehouseAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InkController : ControllerBase
    {
        private readonly WarehouseContext _context;

        public InkController(WarehouseContext context)
        {
            _context = context;
        }

        // GET: api/ink
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var inks = await _context.InkCartridges
                .OrderBy(i => i.DisplayOrder)
                .ToListAsync();

            return Ok(inks);
        }

        // POST: api/ink
        [HttpPost]
        public async Task<IActionResult> AddOrUpdateInk([FromBody] InkCartridge dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Type) ||
                string.IsNullOrWhiteSpace(dto.Color) || string.IsNullOrWhiteSpace(dto.PrinterModel) ||
                dto.Quantity <= 0)
            {
                return BadRequest("Invalid input data. Make sure all fields are filled and quantity > 0.");
            }

            // Normalisasi input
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
                // Update quantity
                existingInk.Quantity += dto.Quantity;
                existingInk.DateAdded = DateTime.UtcNow;

                _context.Update(existingInk);
                await _context.SaveChangesAsync();

                return Ok(new { message = $"Ink updated. Quantity now: {existingInk.Quantity}" });
            }
            else
            {
                // Tambah baru
                var maxOrder = await _context.InkCartridges.MaxAsync(i => (int?)i.DisplayOrder) ?? 0;

                var newInk = new InkCartridge
                {
                    Name = name,
                    Type = type,
                    Color = color,
                    PrinterModel = printerModel,
                    Quantity = dto.Quantity,
                    DateAdded = DateTime.UtcNow,
                    DisplayOrder = maxOrder + 1
                };

                _context.InkCartridges.Add(newInk);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Ink added as new entry.", id = newInk.Id });
            }
        }


        // PUT: api/ink/{id}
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

        // DELETE: api/ink/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInk(int id)
        {
            var ink = await _context.InkCartridges.FindAsync(id);
            if (ink == null)
                return NotFound(new { message = $"Ink with ID {id} not found" });

            _context.InkCartridges.Remove(ink);
            await _context.SaveChangesAsync();

            // Reorder DisplayOrder
            var inks = await _context.InkCartridges
                .OrderBy(i => i.DisplayOrder)
                .ToListAsync();

            for (int i = 0; i < inks.Count; i++)
            {
                inks[i].DisplayOrder = i + 1;
            }

            await _context.SaveChangesAsync();

            return Ok(new { message = $"Ink with ID {id} deleted successfully" });
        }

        // POST: api/ink/request
        [HttpPost("request")]
        public async Task<IActionResult> RequestInk([FromBody] InkRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (dto.Items == null || dto.Items.Count == 0)
                return BadRequest("No ink items provided.");

            foreach (var item in dto.Items)
            {
                var ink = await _context.InkCartridges.FindAsync(item.InkId);
                if (ink == null)
                    return BadRequest($"Ink with ID {item.InkId} not found");

                if (ink.Quantity < item.Quantity)
                    return BadRequest($"Not enough stock for {ink.Name}");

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

            return Ok(new { message = "Ink request processed successfully." });
        }
    }
}
