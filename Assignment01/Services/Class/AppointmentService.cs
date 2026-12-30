using Assignment04.DTOs.AppointmentDTOs;
using Assignment04.Entities;
using Assignment04.Exceptions;
using Assignment04.Repository.Interface;
using Assignment04.Services.Interface;
using AutoMapper;

namespace Assignment04.Services.Class
{
    public class AppointmentService(IAppointmentRepository appointmentRepository,
        IDoctorRepository doctorRepository,IGenericRepository<Patient,int> patientRepository, 
        IMapper mapper, ILogger<AppointmentService> logger, IHolidayService holidayService) : IAppointmentService
    {
        public async Task<IEnumerable<AppointmentDTO>> SearchAsync(int? doctorId, DateOnly? date = null, CancellationToken ct = default)
        {
            var result = await appointmentRepository.SearchAsync(doctorId, date, ct);
            return mapper.Map<IEnumerable<AppointmentDTO>>(result);
        }
        public async Task<AppointmentDTO?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var result = await appointmentRepository.GetByIdWithDetailsAsync(id, ct);
            if (result == null)
                throw new NotfoundException($"Can't find this appointment with this id: {id}");
            return mapper.Map<AppointmentDTO>(result);
        }

        
        public async Task<AppointmentDTO> AddAsync(CreateAppointmentDTO dto, CancellationToken ct = default)
        {
            var doc = await doctorRepository.GetDoctorWithClinicById(dto.DoctorId, ct);
            if (doc == null)
            {
                logger.LogWarning("Booking was rejected because there is no doctor  under this id {doctorId}", dto.DoctorId);
                throw new BadRequestException($"There is no doctor with this id : {dto.DoctorId}");
            }

            if (!await patientRepository.AnyAsync(x => x.id == dto.PatientId, ct))
            {
                logger.LogWarning("Booking was rejected because there is no patient under this id {patientId}", dto.PatientId);
                throw new BadRequestException($"There is no patient with this id : {dto.PatientId}");
            }

            if(await holidayService.IsPublicHolidayAsync(DateOnly.FromDateTime(dto.StartTime), ct))
            {
                logger.LogWarning("Booking rejected for patient {patientId} with doctor {doctorId} at {startTime} because its a public holiday", dto.PatientId, dto.DoctorId, dto.StartTime);
                throw new ConflictException($"this date {dto.StartTime.ToString()} is public holiday day");
            }

            if (!doc.Clinic.IsActive)
            {
                logger.LogWarning("Booking rejected for patient {patientId} with doctor {doctorId} at {startTime} because the clinic {clinicId} isn't active", dto.PatientId, dto.DoctorId, dto.StartTime, doc.ClinicId);
                throw new BadRequestException($"The clinic is in active!!!");
            }

            var end = dto.StartTime.AddMinutes(dto.DurationMinutes);

            if (await appointmentRepository.HasDoctorOverlapAsync(dto.DoctorId, dto.StartTime, end, ct))
            {
                logger.LogWarning("Booking rejected for patient {patientId} with doctor {doctorId} at {startTime} because the doctor is busy", dto.PatientId, dto.DoctorId, dto.StartTime);
                throw new ConflictException($"{doc.FullName} is busy.");
            }

            if (await appointmentRepository.HasPatientOverlapAsync(dto.PatientId, dto.StartTime, end, ct))
            {
                logger.LogWarning("Booking rejected for patient {patientId} with doctor {doctorId} at {startTime} because the patient has another booking", dto.PatientId, dto.DoctorId, dto.StartTime);
                throw new ConflictException($"patient under id {dto.PatientId} overlaping appointment");
            }

            var appointment = mapper.Map<Appointment>(dto);
            var result = await appointmentRepository.AddAsync(appointment);
            if (result < 0)
                throw new ConflictException("Can't add this appointment");

            logger.LogInformation("the appointment was booked for patient {patientId} with doctor {doctorId} at start time of {startTime}",appointment.PatientId, appointment.DoctorId, appointment.StartTime);
            return mapper.Map<AppointmentDTO>(appointment);
        }

        public async Task<bool> CancelAsync(int id, CancellationToken ct = default)
        {
            var appointment = await appointmentRepository.GetByIdAsync(id, ct);
            if (appointment is null)
            {
                logger.LogWarning("Couldn't cancel appointment of {appointmentId} because it doesn't exist", id);
                throw new NotfoundException($"there is no appointment under this id : {id}");
            }
            if (appointment.Status != Entities.Enums.Status.Scheduled || appointment.StartTime <= DateTime.Now)
            {
                logger.LogWarning("Couldn't cancel appointment of {appointmentId} because it is not in scheduled state or because it started already", id);
                throw new ConflictException($"Can't cancel this appointment its current status is : {appointment.Status}");
            }

            appointment.Status = Entities.Enums.Status.Cancelled;
            await appointmentRepository.UpdateAsync(appointment, ct);
            logger.LogInformation("appointment number {appointmentId} was cancenlled successfully", id);
            return true;
        }

        public async Task<bool> CompleteAsync(int id, CancellationToken ct = default)
        {
            var appointment = await appointmentRepository.GetByIdAsync(id, ct);
            if (appointment is null)
            {
                logger.LogWarning("Couldn't complete appointment of {appointmentId} because it doesn't exist", id);
                throw new NotfoundException($"there is no appointment under this id : {id}");
            }
            if (appointment.Status != Entities.Enums.Status.Scheduled || appointment.StartTime >= DateTime.Now)
            {
                logger.LogWarning("Couldn't complete appointment of {appointmentId} because it is not in scheduled state or because it didn't start yet", id);
                throw new ConflictException($"Can't cancel this appointment its current status is : {appointment.Status}");
            }

            appointment.Status = Entities.Enums.Status.Completed;
            await appointmentRepository.UpdateAsync(appointment, ct);
            logger.LogInformation("appointment number {appointmentId} was Completed successfully", id);
            return true;
        }
    }
}
