using Assignment04.DTOs.ClinicDTOs;
using Assignment04.Entities;
using Assignment04.Exceptions;
using Assignment04.Repository.Interface;
using Assignment04.Services.Interface;
using AutoMapper;

namespace Assignment04.Services.Class
{
    
    public class ClinicService: IClinicService
    {
        private readonly IGenericRepository<Clinic, int> _clinicRepository;
        private readonly IMapper _mapper;

        public ClinicService(IGenericRepository<Clinic, int> clinicRepository, IMapper mapper)
        {
            _clinicRepository = clinicRepository;
            _mapper = mapper;
        }

        public async Task<ClinicDTO> CreatClinicAsync(CreateClinicDTO clinic, CancellationToken ct = default)
        {
            if(await _clinicRepository.AnyAsync(x => x.Name == clinic.Name))
            {
                throw new ConflictException($"You can't create a new clinic with this name {clinic.Name} as it already exists.");
            }
            var clinicObject = _mapper.Map<Clinic>(clinic);
            await _clinicRepository.AddAsync(clinicObject, ct);
            return _mapper.Map<ClinicDTO>(clinicObject);
        }

        public async Task<bool> DeleteClinicAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id, ct);
            if (clinic == null) return false;

            return await _clinicRepository.DeleteAsync(clinic) > 0;
        }

        public async Task<IEnumerable<ClinicDTO>> GetAllAsync(CancellationToken ct = default)
        {
            var clinics = await _clinicRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<ClinicDTO>>(clinics);
        }

        public async Task<ClinicDTO> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id, ct);
            return _mapper.Map<ClinicDTO>(clinic);
        }

        public async Task<bool> UpdateClinicAsync(int id, UpdateClinicDTO clinic, CancellationToken ct = default)
        {
            var clinicObject = await _clinicRepository.GetByIdAsync(id, ct);

            if (clinicObject == null) throw new NotfoundException("Clinic wasn't found.");

            if (await _clinicRepository.AnyAsync(x => x.Name == clinic.Name))
            {
                throw new ConflictException($"A clinic with this name {clinic.Name} already exists.");
            }

            _mapper.Map(clinic, clinicObject);

            return await _clinicRepository.UpdateAsync(clinicObject) > 0;
        }

        public async Task<bool> UpdateClinicStatusAsync(int id, UpdateClinicStatusDTO status, CancellationToken ct = default)
        {
            var clinicObject = await _clinicRepository.GetByIdAsync(id, ct);

            if (clinicObject == null) return false;

            clinicObject.IsActive = status.Status;
            return await _clinicRepository.UpdateAsync(clinicObject) > 0;
        }
    }
}
