using Assignment04.DTOs.AppointmentDTOs;
using Assignment04.DTOs.ClinicDTOs;
using Assignment04.DTOs.DoctorDTOs;
using Assignment04.DTOs.PatientDTOs;
using Assignment04.Entities;
using AutoMapper;

namespace Assignment04.Profiles
{
    public class AutoMappingProfile: Profile
    {
        public AutoMappingProfile()
        {
            MapClinic();
            MapDoctor();
            MapPatient();
            MapAppointment();

        }

        private void MapClinic()
        {
            CreateMap<Clinic, ClinicDTO>();
            CreateMap<CreateClinicDTO, Clinic>();
            CreateMap<UpdateClinicDTO, Clinic>();
        }

        private void MapDoctor()
        {
            CreateMap<Doctor, DoctorDTO>()
               .ForMember(dest => dest.ClinicName,
               opt => opt.MapFrom(src => src.Clinic.Name));
            CreateMap<CreateDoctorDTO, Doctor>();
            CreateMap<UpdateDoctorDTO, Doctor>();
        }

        private void MapPatient()
        {
            CreateMap<Patient, PatientDTO>();
            CreateMap<PatientDTO, Patient>();
            CreateMap<CreatePatientDTO, Patient>();
            CreateMap<UpdatePatientDTO, Patient>();
        }

        private void MapAppointment()
        {
            CreateMap<Appointment, AppointmentDTO>()
                .ForMember(d => d.ClinicName, 
                opt => opt.MapFrom(s => s.Doctor.Clinic.Name))
                .ForMember(d => d.DoctorName,
                opt => opt.MapFrom(s => s.Doctor.FullName))
                .ForMember(d => d.PatientName,
                opt => opt.MapFrom(s => s.Patient.FullName));
            CreateMap<CreateAppointmentDTO, Appointment>()
                .ForMember(d => d.EndTime,
                opt => opt.MapFrom(s => s.StartTime.AddMinutes(s.DurationMinutes)));
        }
    }
}
