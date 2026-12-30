using Assignment04.Entities.Enums;

namespace Assignment04.Entities
{
    public class Appointment: BaseEntity<int>
    {
        public Doctor Doctor { get; set; }
        public int DoctorId { get; set; }
        public Patient Patient { get; set; }
        public int PatientId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public Status Status { get; set; }
    }
}
