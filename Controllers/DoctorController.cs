using Clinic_Mangement_system.DTOs.ClinicsDto;
using Clinic_Mangement_system.DTOs.DocorsDto;
using Clinic_Mangement_system.Service.Contract;
using Microsoft.AspNetCore.Mvc;

namespace Clinic_Mangement_system.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class DoctorController:ControllerBase
    {
        private readonly IDoctorService _doctorService;

        public DoctorController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }
        // Get:api/Clinics
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAllAsync(CancellationToken ct)
        {
            var result = await _doctorService.GetAllDoctorsWithClinicName(ct);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public ActionResult<DoctorDto> GetById(int id, CancellationToken ct)
        {
            var result = _doctorService.GetByIDAsync(id, ct);
            if (result is null)
            {
                return NotFound();//404
            }
            else
            {
                return Ok(result);
            }

        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateAsync(CreateDoctorDto createdoctorDto, CancellationToken ct)
        {
            var result = await _doctorService.AddDoctor(createdoctorDto, ct);
            if (!result)
                return BadRequest("Clinic not found or doctor could not be added.");

            return StatusCode(StatusCodes.Status201Created);
        }
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]


        public async Task<IActionResult> update(int id, UpdateDoctorDto updateDoctor, CancellationToken ct)
        {
            var result = await _doctorService.UpdateAsync(updateDoctor, id, ct);
            if (result)
            {
                return NoContent();//204
            }
            return NotFound();
        }
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]


        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var result = await _doctorService.DeleteAsync(id, ct);
            if (result)
            {
                return NoContent();//204
            }
            return NotFound();
        }
    }
}
