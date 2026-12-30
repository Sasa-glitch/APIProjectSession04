using Assignment04.DTOs.AppointmentDTOs;
using FluentValidation;

namespace Assignment04.Validators.Appointment
{
    public class CreateAppointmentDTOValidator: AbstractValidator<CreateAppointmentDTO>
    {
        private static readonly int[] AllowedDurations = [15, 30, 45, 60];
        public CreateAppointmentDTOValidator()
        {
            RuleFor(x => x.DoctorId).GreaterThan(0);
            RuleFor(x => x.PatientId).GreaterThan(0);
            RuleFor(x => x.StartTime).GreaterThan(_ => DateTime.Now);
            RuleFor(x => x.DurationMinutes).Must(x => AllowedDurations.Contains(x));

        }
    }
}
