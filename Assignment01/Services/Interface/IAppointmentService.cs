using Assignment04.DTOs.AppointmentDTOs;

namespace Assignment04.Services.Interface
{
    public interface IAppointmentService
    {
        Task<IEnumerable<AppointmentDTO>> SearchAsync(int? doctorId, DateOnly? date = null, CancellationToken ct = default);
        Task<AppointmentDTO?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<AppointmentDTO> AddAsync(CreateAppointmentDTO dto, CancellationToken ct = default);
        Task<bool> CancelAsync(int id, CancellationToken ct = default);
        Task<bool> CompleteAsync(int id, CancellationToken ct = default);)
    }
}
