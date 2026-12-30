using Assignment04.DTOs.DoctorDTOs;
using Assignment04.Entities;
using Assignment04.Exceptions;
using Assignment04.Repository.Interface;
using Assignment04.Services.Interface;
using AutoMapper;

namespace Assignment04.Services.Class
{
    public class DoctorService: IDoctorService
    {
        private readonly IDoctorRepository _doctorRepository;
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly IMapper _mapper;

        public DoctorService(IDoctorRepository doctorRepository,IAppointmentRepository appointmentRepository, IMapper mapper)
        {
            _doctorRepository = doctorRepository;
            _appointmentRepository = appointmentRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DoctorDTO>> GetAllAsync(CancellationToken ct = default)
        {
            var doctors = await _doctorRepository.GetAllDoctorWithClinicsAsync(ct);
            var result = _mapper.Map<IEnumerable<DoctorDTO>>(doctors);
            return result;
        }

        public async Task<DoctorDTO> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetDoctorWithClinicById(id, ct);
            var result = _mapper.Map<DoctorDTO>(doctor);
            return result;
        }

        public async Task<DoctorDTO> CreatDoctorAsync(CreateDoctorDTO dto, CancellationToken ct = default)
        {
            var doctor = _mapper.Map<Doctor>(dto);
            await _doctorRepository.AddAsync(doctor, ct);
            return _mapper.Map<DoctorDTO>(doctor);

        }

        public async Task<bool> UpdateDoctorAsync(int id, UpdateDoctorDTO dto, CancellationToken ct = default)
        {
            var doc = await _doctorRepository.GetByIdAsync(id, ct);
            if (doc is null) return false;

            _mapper.Map(dto, doc);

            return await _doctorRepository.UpdateAsync(doc, ct) > 0;
        }

        public async Task<bool> DeleteDoctorAsync(int id, CancellationToken ct = default)
        {
            var doc = await _doctorRepository.GetByIdAsync(id, ct);
            if (doc is null)
            {
                throw new NotfoundException($"Can't find a doctor with this id : {id}");
            }
            if (await _appointmentRepository.DoesTheDoctorHasAppointmentsAsync(id, ct))
                throw new ConflictException("Can't delete this doctor he/she has scheduled appoinments");
            return await _doctorRepository.DeleteAsync(doc, ct) > 0;
        }

        

        
    }
}
