using HospitalApi.DTOs;
using HospitalApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _service;

        public PatientsController(IPatientService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? search = null)
        {
            var patients = await _service.GetAllAsync(search);
            return Ok(patients);
        }

        [HttpGet("{pesel}")]
        public async Task<IActionResult> GetByPesel(string pesel)
        {
            var patient = await _service.GetByPeselAsync(pesel);
            if (patient is null)
                return NotFound(new { message = $"Patient with PESEL '{pesel}' not found." });

            return Ok(patient);
        }

        [HttpPost("{id:int}/bedassignments")]
        public Task<IActionResult> CreateBedAssignment(int id, [FromBody] BedAssignmentCreateDto request)
        {
            return CreateBedAssignmentInternal(id.ToString(), request);
        }

        [HttpPost("{pesel}/bedassignments")]
        public Task<IActionResult> CreateBedAssignment(string pesel, [FromBody] BedAssignmentCreateDto request)
        {
            return CreateBedAssignmentInternal(pesel, request);
        }

        private async Task<IActionResult> CreateBedAssignmentInternal(string pesel, BedAssignmentCreateDto request)
        {
            var result = await _service.CreateBedAssignmentAsync(pesel, request);

            if (result.StatusCode != 201)
            {
                return StatusCode(result.StatusCode, new { message = result.Message });
            }

            return StatusCode(201, result.BedAssignment);
        }
    }
}
