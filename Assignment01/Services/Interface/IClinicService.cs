using Assignment04.DTOs.ClinicDTOs;

namespace Assignment04.Services.Interface
{
    public interface IClinicService
    {
        public Task<IEnumerable<ClinicDTO>> GetAllAsync(CancellationToken ct = default);
        public Task<ClinicDTO> GetByIdAsync(int id, CancellationToken ct = default);
        public Task<ClinicDTO> CreatClinicAsync(CreateClinicDTO clinic, CancellationToken ct = default);
        public Task<bool> UpdateClinicAsync(int id,UpdateClinicDTO clinic, CancellationToken ct = default);
        public Task<bool> DeleteClinicAsync(int id, CancellationToken ct = default);
        public Task<bool> UpdateClinicStatusAsync(int id, UpdateClinicStatusDTO status, CancellationToken ct = default);
    }
}
