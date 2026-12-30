namespace Assignment04.DTOs.DoctorDTOs
{
    public class CreateDoctorDTO
    {
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string? Title { get; set; } = default!;
        public int YearsOfExperience { get; set; }
        public int ClinicId { get; set; }
    }
}
