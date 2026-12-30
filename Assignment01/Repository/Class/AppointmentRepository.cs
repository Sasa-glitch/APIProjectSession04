using Assignment04.Contexts;
using Assignment04.Entities;
using Assignment04.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace Assignment04.Repository.Class
{
    public class AppointmentRepository : GenericRepository<Appointment, int>, IAppointmentRepository
    {
        private readonly ClinicDbContext _context;

        public AppointmentRepository(ClinicDbContext context): base(context)
        {
            _context = context;
        }

        public async Task<bool> DoesTheDoctorHasAppointmentsAsync(int id, CancellationToken ct = default)
        {
           return await _context.Appointments.AnyAsync(x => x.DoctorId == id && x.Status == Entities.Enums.Status.Scheduled, ct);
        }

        public async Task<bool> DoesThePatientHasAppointmentsAsync(int id, CancellationToken ct = default)
        {
            return await _context.Appointments.AnyAsync(x => x.PatientId == id && x.Status == Entities.Enums.Status.Scheduled, ct);
        }

        public async Task<Appointment?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default)
        {
           return await _context.Appointments.Include(x => x.Patient).Include(x => x.Doctor).ThenInclude(x => x.Clinic).FirstOrDefaultAsync(x => x.id == id, ct);
        }

        public async Task<bool> HasDoctorOverlapAsync(int doctorId, DateTime startTime, DateTime endTime, CancellationToken ct = default)
        {
            return await _context.Appointments.AnyAsync(x => x.DoctorId == doctorId && x.EndTime > startTime && x.StartTime < endTime && x.Status == Entities.Enums.Status.Scheduled);
        }

        public async Task<bool> HasPatientOverlapAsync(int patientId, DateTime startTime, DateTime endTime, CancellationToken ct = default)
        {
            return await _context.Appointments.AnyAsync(x => x.PatientId == patientId && x.EndTime > startTime && x.StartTime < endTime && x.Status == Entities.Enums.Status.Scheduled);
        }

        public async Task<IEnumerable<Appointment>> SearchAsync(int? doctorId, DateOnly? date = null, CancellationToken ct = default)
        {
            var query = _context.Appointments.Include(x => x.Patient).Include(x => x.Doctor).ThenInclude(x => x.Clinic).AsNoTracking();
            if(doctorId is not null)
            {
                query.Where(x => x.DoctorId  == doctorId);
            }
            if(date is not null)
            {
                query.Where(x => DateOnly.FromDateTime(x.StartTime) == date);
            }
            return await query.OrderBy(x => x.StartTime).ToListAsync(ct);
        }

        public async Task<IEnumerable<Appointment>> SearchPatientAppointmentsAsync(int id, CancellationToken ct = default)
        {
            return await _context.Appointments.AsNoTracking().Where(x => x.PatientId == id).ToListAsync(ct);
        }
    }
}
