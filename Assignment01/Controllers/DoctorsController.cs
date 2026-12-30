using Assignment04.DTOs.DoctorDTOs;
using Assignment04.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Assignment04.Controllers
{
    public class DoctorsController: ApiBaseController
    {
        private readonly IDoctorService _doctorService;

        public DoctorsController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<DoctorDTO>>> GetAll(CancellationToken ct = default)
        {
            var result = await _doctorService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DoctorDTO>> GetById(int id, CancellationToken ct = default)
        {
            var result = await _doctorService.GetByIdAsync(id, ct);
            if (result is null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<DoctorDTO>> CreateDoctor(CreateDoctorDTO dto, CancellationToken ct = default)
        {
            var result = await _doctorService.CreatDoctorAsync(dto, ct);
            return CreatedAtAction("GetById", new { id = result.id }, result);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<DoctorDTO>> UpdateDoctor(int id, UpdateDoctorDTO dto, CancellationToken ct = default)
        {
            var result = await _doctorService.UpdateDoctorAsync(id, dto, ct);
            return result ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<DoctorDTO>> DeleteDoctor(int id, CancellationToken ct = default)
        {
            var result = await _doctorService.DeleteDoctorAsync(id, ct);
            return result ? NoContent() : NotFound();
        }
    }
}
