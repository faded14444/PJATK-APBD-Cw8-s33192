using HospitalApi.DTOs;
using HospitalApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AvailableBedsController : ControllerBase
    {
        private readonly IAvailableBedsService _service;

        public AvailableBedsController(IAvailableBedsService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> FindAvailable([FromBody] AvailableBedsQueryDto query)
        {
            if (string.IsNullOrWhiteSpace(query.BedType))
                return BadRequest(new { message = "'bedType' is required." });

            if (string.IsNullOrWhiteSpace(query.Ward))
                return BadRequest(new { message = "'ward' is required." });

            var results = await _service.FindAvailableBedsAsync(query);
            return Ok(results);
        }
    }
}
