using Assignment04.DTOs.AppointmentDTOs;
using Assignment04.DTOs.PatientDTOs;
using Assignment04.Exceptions;
using Assignment04.Services.Interface;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Assignment04.Controllers
{
    public class PatientController(IPatientService patientService, IValidator<CreatePatientDTO> createValidator, IValidator<UpdatePatientDTO> updateValidator) : ApiBaseController
    {

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<PatientDTO>>> GetAll(CancellationToken ct = default)
        {
            var result = await patientService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id:int}/appointments")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<AppointmentDTO>> GetAppointments(int id, CancellationToken ct = default)
        {
            var result = await patientService.SearchPatientAppointmentsAsync(id, ct);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PatientDTO>> GetById(int id, CancellationToken ct = default)
        {
            var result = await patientService.GetByIdAsync(id, ct);
            if (result is null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PatientDTO>> CreatePatient(CreatePatientDTO dto, CancellationToken ct = default)
        {
            var validationResult = await createValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
                return ValidationProblem(ToModelState(validationResult));

            var result = await patientService.AddPatientAsync(dto, ct);
            if (result is null) throw new NotfoundException("Can't find this patient");
            return CreatedAtAction("GetById", new { id = result.Id }, result);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PatientDTO>> UpdatePatient(int id, UpdatePatientDTO dto, CancellationToken ct = default)
        {
            var validationResult = await updateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
                return ValidationProblem(ToModelState(validationResult));

            var result = await patientService.UpdatePatient(id, dto, ct);
            return result ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<PatientDTO>> DeletePatient(int id, CancellationToken ct = default)
        {
            var result = await patientService.DeletePatient(id, ct);
            return result ? NoContent() : NotFound();
        }
    }
}
