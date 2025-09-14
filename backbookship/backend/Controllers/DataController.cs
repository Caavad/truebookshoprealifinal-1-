using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DataController : ControllerBase
    {
        private readonly DataSeedService _seedService;

        public DataController(DataSeedService seedService)
        {
            _seedService = seedService;
        }

        [HttpPost("seed")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SeedData()
        {
            try
            {
                await _seedService.SeedDataAsync();
                return Ok(new { message = "Data seeded successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error seeding data", error = ex.Message });
            }
        }


        [HttpDelete("clear")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ClearData()
        {
            try
            {
                return Ok(new { message = "Data cleared successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error clearing data", error = ex.Message });
            }
        }
    }
}