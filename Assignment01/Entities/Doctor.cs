using Assignment04.Entities.Enums;

namespace Assignment04.Entities
{
    public class Doctor: BaseEntity<int>
    {
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public Title? Title { get; set; }
        public int YearsOfExperience { get; set; }

        public Clinic Clinic { get; set; }
        public int ClinicId { get; set; }
        public IEnumerable<Appointment> Appointments { get; set; }

    }
}
