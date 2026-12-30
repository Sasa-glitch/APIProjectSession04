using Assignment04.DTOs.AppointmentDTOs;
using Assignment04.Exceptions;
using Assignment04.Services.Interface;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Assignment04.Controllers
{
    public class AppointmentController(
        IAppointmentService appointmentService,
        IValidator<CreateAppointmentDTO> createAppointmentValidator
        ): ApiBaseController
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AppointmentDTO>>> GetAll(int? doctorId, DateOnly? date, CancellationToken ct = default)
        {
           return Ok(await appointmentService.SearchAsync(doctorId, date, ct));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<AppointmentDTO >> Get(int id, CancellationToken ct = default)
        {
            var appointment = await appointmentService.GetByIdAsync(id,ct);
            return Ok(appointment);
        }

        [HttpPost]
        public async Task<ActionResult<AppointmentDTO>> Create(CreateAppointmentDTO dto, CancellationToken ct = default)
        {
            var result = await createAppointmentValidator.ValidateAsync(dto, ct);
            if (!result.IsValid)
                return ValidationProblem(ToModelState(result));
            
            var appointment = await appointmentService.AddAsync(dto, ct);
            return CreatedAtAction("Get",new {id = appointment.Id}, appointment);
        }

        [HttpPost("{id:int}/cancel")]
        public async Task<IActionResult> Cancel(int id, CancellationToken ct = default)
        {

            var result = await appointmentService.CancelAsync(id, ct);
            return result ? NoContent() : NotFound();
        }

        [HttpPost("{id:int}/Complete")]
        public async Task<IActionResult> Complate(int id, CancellationToken ct = default)
        {

            var result = await appointmentService.CompleteAsync(id, ct);
            return result ? NoContent() : NotFound();
        }
    }
}
