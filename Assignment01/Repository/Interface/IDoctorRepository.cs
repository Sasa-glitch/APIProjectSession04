using Assignment04.Entities;

namespace Assignment04.Repository.Interface
{
    public interface IDoctorRepository : IGenericRepository<Doctor, int>
    {
        Task<IEnumerable<Doctor>> GetAllDoctorWithClinicsAsync(CancellationToken ct = default);
        Task<Doctor> GetDoctorWithClinicById(int id, CancellationToken ct = default);
    }
}
