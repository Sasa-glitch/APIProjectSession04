namespace Assignment04.DTOs.ClinicDTOs
{
    public class CreateClinicDTO
    {
        public string Name { get; set; } = default!;
        public string Specialty { get; set; } = default!;
        public string Location { get; set; } = default!;
        public string Phone { get; set; } = default!;
    }
}
