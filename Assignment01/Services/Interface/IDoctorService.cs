using Assignment04.DTOs.ClinicDTOs;
using Assignment04.DTOs.DoctorDTOs;

namespace Assignment04.Services.Interface
{
    public interface IDoctorService
    {
        public Task<IEnumerable<DoctorDTO>> GetAllAsync(CancellationToken ct = default);
        public Task<DoctorDTO> GetByIdAsync(int id, CancellationToken ct = default);
        public Task<DoctorDTO> CreatDoctorAsync(CreateDoctorDTO dto, CancellationToken ct = default);
        public Task<bool> UpdateDoctorAsync(int id, UpdateDoctorDTO dto, CancellationToken ct = default);
        public Task<bool> DeleteDoctorAsync(int id, CancellationToken ct = default);
    }
}
