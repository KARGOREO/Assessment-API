using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using RiceInspectionApp.Models;
using RiceInspectionApp.Services;

namespace RiceInspectionApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InspectionsController : ControllerBase
    {
        private readonly MongoDbGenericService<InspectionsModel> _service;

        public InspectionsController(MongoDbGenericService<InspectionsModel> service)
        {
            _service = service;
        }
        [HttpGet("history")]
        public async Task<IActionResult> GetHistory(
           [FromQuery] string? search,
           [FromQuery] DateTime? fromDate,
           [FromQuery] DateTime? toDate,
           [FromQuery] int currentPage = 1,
           [FromQuery] int pageSize = 10)
        {
            var allInspections = await _service.GetAllAsync();

            // 1. Filter by search (name, inspectionID หรือ note)
            if (!string.IsNullOrEmpty(search))
            {
                allInspections = allInspections
                    .Where(x =>
                        (x.Id == search) )
                    .ToList();
            }

            // 2. Filter by date
            if (fromDate.HasValue)
                allInspections = allInspections.Where(x => x.CreateDate >= fromDate.Value).ToList();

            if (toDate.HasValue)
                allInspections = allInspections.Where(x => x.CreateDate <= toDate.Value).ToList();

            // 3. Pagination
            int totalItems = allInspections.Count;
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var pagedData = allInspections
                .Skip((currentPage - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return Ok(new
            {
                currentPage,
                totalPages,
                data = pagedData
            });
        }
        // GET /api/riceinspections/{id}
        [HttpGet("history/{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            if (!ObjectId.TryParse(id, out ObjectId objectId))
            {
                return BadRequest(new { message = "Invalid id format" });
            }
            var item = await _service.GetByIdAsync(objectId);

            if (item == null)
                return NotFound(new { message = "RiceInspection not found" });

            return Ok(item);
        }
        [HttpPost("history")]
        public async Task<IActionResult> Post([FromBody] InspectionsModel newInspection)
        {
            newInspection.CreateDate = DateTime.Now;
            await _service.CreateAsync(newInspection);
            return Ok(newInspection);
        }
        [HttpPut("history/{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] InspectionsModel updateDto)
        {
            if (!ObjectId.TryParse(id, out ObjectId objectId))
            {
                return BadRequest(new { message = "Invalid id format" });
            }
            var existing = await _service.GetByIdAsync(objectId);
            if (existing == null)
                return NotFound(new { message = "RiceInspection not found" });

            // อัปเดตเฉพาะ field ที่ส่งมา
            if (updateDto.Note != null) existing.Note = updateDto.Note;
            if (updateDto.Price != null) existing.Price = updateDto.Price;
            if (updateDto.SamplingDate != null) existing.SamplingDate = updateDto.SamplingDate;
            if (updateDto.SamplingPoint != null) existing.SamplingPoint = updateDto.SamplingPoint;
            updateDto.UpdateDate = DateTime.Now;
            await _service.UpdateAsync(objectId, existing);
            return Ok(existing);
        }
        [HttpDelete("history/{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            if (!ObjectId.TryParse(id, out ObjectId objectId))
            {
                return BadRequest(new { message = "Invalid id format" });
            }
            var item = await _service.GetByIdAsync(objectId);

            if (item == null)
                return NotFound(new { message = "RiceInspection not found" });

            await _service.DeleteAsync(objectId);
            return NoContent();
        }
    }
}
