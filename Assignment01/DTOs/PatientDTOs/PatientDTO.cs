using Assignment04.Entities.Enums;

namespace Assignment04.DTOs.PatientDTOs
{
    public class PatientDTO
    {
        public int Id { get; set; }
        public string FullName { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string? Email { get; set; } = default!;
        public DateOnly DateOfBirth { get; set; }
        public string Gender { get; set; } = default!;
    }
}
