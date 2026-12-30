using Assignment04.Entities.Enums;

namespace Assignment04.Entities
{
    public class Patient: BaseEntity<int>
    {
        public string FullName { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string? Email { get; set; } = default!;
        public DateOnly DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public IEnumerable<Appointment> Appointments { get; set; }

    }
}
