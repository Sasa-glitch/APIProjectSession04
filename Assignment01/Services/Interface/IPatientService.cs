using Assignment04.DTOs.AppointmentDTOs;
using Assignment04.DTOs.PatientDTOs;

namespace Assignment04.Services.Interface
{
    public interface IPatientService
    {
        Task<IEnumerable<PatientDTO>> GetAllAsync(CancellationToken ct = default);
        Task<IEnumerable<AppointmentDTO>> SearchPatientAppointmentsAsync(int id, CancellationToken ct = default);
        Task<PatientDTO?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<PatientDTO?> AddPatientAsync(CreatePatientDTO dto, CancellationToken ct = default);
        Task<bool> UpdatePatient(int id, UpdatePatientDTO dto, CancellationToken ct = default);
        Task<bool> DeletePatient (int id, CancellationToken ct = default);
    }
}
