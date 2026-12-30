namespace Assignment04.DTOs.PatientDTOs
{
    public class CreatePatientDTO
    {
        public string FullName { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string? Email { get; set; } = default!;
        public DateOnly DateOfBirth { get; set; }
        public string Gender { get; set; } = default!;
    }
}
