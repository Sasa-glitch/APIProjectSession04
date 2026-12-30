using Assignment04.Contexts;
using Assignment04.Entities;
using Assignment04.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace Assignment04.Repository.Class
{
    public class DoctorRepository : GenericRepository<Doctor, int>, IDoctorRepository
    {
        private readonly ClinicDbContext _context;

        public DoctorRepository(ClinicDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Doctor>> GetAllDoctorWithClinicsAsync(CancellationToken ct = default)
        {
            return await _context.Doctors.Include(x => x.Clinic).AsNoTracking().ToListAsync(ct);
        }

        public async Task<Doctor> GetDoctorWithClinicById(int id, CancellationToken ct = default)
        {
            return await _context.Doctors.Include(x => x.Clinic).AsNoTracking().FirstOrDefaultAsync(x => x.id == id);
        }
    }
}
