using Microsoft.AspNetCore.Mvc;
using RiceInspectionApp.Models;
using RiceInspectionApp.Services;

namespace RiceInspectionApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StandardController : ControllerBase
    {
        private readonly MongoDbGenericService<StandardModel> _service;

        public StandardController(MongoDbGenericService<StandardModel> service)
        {
            _service = service;
        }

        // GET /api/standard
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _service.GetAllAsync();
            return Ok(new
            {
                data = list
            });
        }

        // POST /api/standard
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] StandardModel standard)
        {
            await _service.CreateAsync(standard);
            return Ok(standard);
        }
    }
}
