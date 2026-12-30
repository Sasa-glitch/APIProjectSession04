using Assignment04.DTOs.ClinicDTOs;
using Assignment04.DTOs.PatientDTOs;
using FluentValidation;

namespace Assignment04.Validators.Patient
{
    public class CreatePatientDTOValidator: AbstractValidator<CreatePatientDTO>
    {
        public CreatePatientDTOValidator()
        {
            RuleFor(x => x.FullName).NotEmpty().Length(3, 100);
            RuleFor(x => x.Phone).NotEmpty().Matches(@"^(?:\\+?20|0)?1[0125]\\d{8}$");
            RuleFor(x => x.Email).EmailAddress().MaximumLength(100).When(x => !string.IsNullOrEmpty(x.Email));
            RuleFor(x => x.DateOfBirth).LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.Now));
            RuleFor(x => x.Gender).IsInEnum();
        }
    }
}
