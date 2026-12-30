using Assignment04.Entities;

namespace Assignment04.Repository.Interface
{
    public interface IAppointmentRepository: IGenericRepository<Appointment, int>
    {
        Task<IEnumerable<Appointment>> SearchAsync(int? doctorId, DateOnly? date, CancellationToken ct = default);
        Task<IEnumerable<Appointment>> SearchPatientAppointmentsAsync(int id, CancellationToken ct = default);
        Task<Appointment?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default);
        Task<bool> HasDoctorOverlapAsync(int doctorId, DateTime startTime, DateTime endTime, CancellationToken ct = default);
        Task<bool> HasPatientOverlapAsync(int patientId, DateTime startTime, DateTime endTime, CancellationToken ct = default);
        Task<bool> DoesTheDoctorHasAppointmentsAsync(int id, CancellationToken ct = default);
        Task<bool> DoesThePatientHasAppointmentsAsync(int id, CancellationToken ct = default);


    }
}
