using Clinic_Mangement_system.DTOs.ClinicsDto;
using Clinic_Mangement_system.Service.Contract;
using Microsoft.AspNetCore.Mvc;

namespace Clinic_Mangement_system.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class ClinicsController : ControllerBase
    {
        private IClinicService _ClinicRepository;

        public ClinicsController(IClinicService clinicRepository)
        {
            _ClinicRepository = clinicRepository;
        }


        // Get:api/Clinics
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<ClinicDto>>> GetAllAsync(CancellationToken ct)
        {
          var result= await _ClinicRepository.GetAllAsync(ct);
            return Ok(result);
        }
        [HttpGet("{id:int}")]
        public ActionResult<ClinicDto> GetById(int id,CancellationToken ct)
        {
            var result=_ClinicRepository.GetByIDAsync(id, ct);
            if(result is null)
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
        public async Task<ActionResult<ClinicDto>> CreateAsync(CreateClinicDto createClinicDto,CancellationToken ct)
        {
          var result= await _ClinicRepository.CreateAsync(createClinicDto,ct);
            return CreatedAtAction("GetById",new { id = result.Id },result);
        }
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]


        public async Task<IActionResult> update (int id, UpdateClinicDto updateClinic,CancellationToken ct)
        {
           var result=await _ClinicRepository.UpdateAsync(updateClinic,id,ct);
            if(result)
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
            var result = await _ClinicRepository.DeleteAsync( id, ct);
            if (result)
            {
                return NoContent();//204
            }
            return NotFound();
        }
        [HttpDelete("{id:int}/status")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]


        public async Task<IActionResult> Patch(int id, CancellationToken ct)
        {
            var result = await _ClinicRepository.ChangeStatusAsync( id, ct);
            if (result)
            {
                return NoContent();//204
            }
            return NotFound();
        }


    }
}
