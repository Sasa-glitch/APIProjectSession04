using Assignment04.DTOs.ClinicDTOs;
using Assignment04.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Assignment04.Controllers
{
    public class ClinicsController(IClinicService clinicService): ApiBaseController
    {
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ClinicDTO>>> GetAll(CancellationToken ct = default)
        {
            var result = await clinicService.GetAllAsync(ct);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ClinicDTO>> GetById(int id, CancellationToken ct = default)
        {
            var result = await clinicService.GetByIdAsync(id, ct);
            if (result is null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ClinicDTO>> CreateClinic(CreateClinicDTO dto, CancellationToken ct = default)
        {
            var result = await clinicService.CreatClinicAsync(dto, ct);
            return CreatedAtAction("GetById",new {id = result.id }, result);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ClinicDTO>> UpdateClinic(int id, UpdateClinicDTO dto, CancellationToken ct = default)
        {
            var result = await clinicService.UpdateClinicAsync(id, dto, ct);
            return result ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ClinicDTO>> DeleteClinic(int id, CancellationToken ct = default)
        {
            var result = await clinicService.DeleteClinicAsync(id, ct);
            return result ? NoContent() : NotFound();
        }

        [HttpPatch("{id:int}/Status")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType (StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ChangeStatus(int id,UpdateClinicStatusDTO dto,CancellationToken ct = default)
        {
            var result = await clinicService.UpdateClinicStatusAsync(id, dto, ct);
            return (result ? NoContent() : NotFound());
        }
    }
}
