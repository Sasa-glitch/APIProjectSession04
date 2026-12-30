using Assignment04.DTOs.AppointmentDTOs;
using Assignment04.DTOs.PatientDTOs;
using Assignment04.Entities;
using Assignment04.Exceptions;
using Assignment04.Repository.Class;
using Assignment04.Repository.Interface;
using Assignment04.Services.Interface;
using AutoMapper;

namespace Assignment04.Services.Class
{
    public class PatientService(IGenericRepository<Patient, int> patientRepository, IAppointmentRepository appointmentRepository, IMapper mapper) : IPatientService
    { 
        public async Task<IEnumerable<PatientDTO>> GetAllAsync(CancellationToken ct = default)
        {
            var patients = await patientRepository.GetAllAsync(ct);
            return mapper.Map<IEnumerable<PatientDTO>>(patients);
        }

        public async Task<IEnumerable<AppointmentDTO>> SearchPatientAppointmentsAsync(int id, CancellationToken ct = default)
        {
            if (await patientRepository.GetByIdAsync(id) is null) throw new NotfoundException($"There is no patient under this id : {id}");
            var appointments = await appointmentRepository.SearchPatientAppointmentsAsync(id, ct);
            return mapper.Map<IEnumerable<AppointmentDTO>>(appointments);
        }

        public async Task<PatientDTO?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var patient = await patientRepository.GetByIdAsync(id, ct);
            return mapper.Map<PatientDTO?>(patient);
        }

        public async Task<PatientDTO?> AddPatientAsync(CreatePatientDTO dto, CancellationToken ct = default)
        {
            if(await patientRepository.AnyAsync(x => x.Phone == dto.Phone))
                throw new ConflictException("This phone already exists.");
            var patient = mapper.Map<Patient>(dto);
            await patientRepository.AddAsync(patient);
            return mapper.Map<PatientDTO>(patient);
        }
        public async Task<bool> UpdatePatient(int id, UpdatePatientDTO dto, CancellationToken ct = default)
        {
            if (await patientRepository.AnyAsync(x => x.Phone == dto.Phone))
                throw new ConflictException("This phone already exists.");

            var patient = await patientRepository.GetByIdAsync(id, ct);
            if(patient is null)
            {
                throw new NotfoundException("Can't find this patient");
            }
            mapper.Map(dto, patient);
            return await patientRepository.UpdateAsync(patient) > 0;
        }

        public async Task<bool> DeletePatient(int id, CancellationToken ct = default)
        {
            var patient = await patientRepository.GetByIdAsync(id, ct);
            if (patient is null)
            {
                throw new NotfoundException("Can't find this patient");
            }
            if (await appointmentRepository.DoesThePatientHasAppointmentsAsync(id, ct))
                throw new ConflictException("Can't delete this patient he/she has scheduled appoinments");
            return await patientRepository.DeleteAsync(patient) > 0;
        }

        
    }
}
