using AutoMapper;
using Clinic_Mangement_system.DTOs.ClinicsDto;
using Clinic_Mangement_system.Entities;
using Clinic_Mangement_system.Repository.Contract;
using Clinic_Mangement_system.Service.Contract;

namespace Clinic_Mangement_system.Service.Class
{
    public class ClinicService : IClinicService
    {
        private IGenericRepository<Clinics, int> _ClinicRepository;
        private readonly IMapper _mapper;

        public ClinicService(IGenericRepository<Clinics,int> ClinicRepository,IMapper mapper) 
        {
            _ClinicRepository = ClinicRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct)
        {
         var clinics= await _ClinicRepository.GetAllAsync(ct);
           var AllClinic= _mapper.Map<IEnumerable<ClinicDto>>(clinics);
            return AllClinic;
        }

        public async Task<ClinicDto?> GetByIDAsync(int id, CancellationToken ct)
        {
           var clinic= await _ClinicRepository.GetByIdAsync(id, ct);
            var clinicDto = _mapper.Map<ClinicDto>(clinic);
            return clinicDto;

        }
        public async Task<ClinicDto> CreateAsync(CreateClinicDto createdto, CancellationToken ct=default)
        {

            var clinic = _mapper.Map<Clinics>(createdto);
           await _ClinicRepository.AddAsync(clinic);
            return _mapper.Map<ClinicDto>(clinic);
        }

        public async Task<bool> UpdateAsync(UpdateClinicDto updateClinicdto, int id, CancellationToken ct)
        {
          var clinic=  await _ClinicRepository.GetByIdAsync(id, ct);
            if (clinic is null)
                return false;
            //todo:checkName
            _mapper.Map(updateClinicdto, clinic);
          return  await  _ClinicRepository.UpdateAsync(clinic)>0;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct)
        {
            var clinic = await _ClinicRepository.GetByIdAsync(id, ct);
            if (clinic is null)
                return false;
          return await  _ClinicRepository.DeleteAsync(clinic)>0;
        }
        public async Task<bool> ChangeStatusAsync(int id, CancellationToken ct)
        {
            var clinic = await _ClinicRepository.GetByIdAsync(id, ct);
            if (clinic is null)
                return false;
            clinic.IsActive=!clinic.IsActive;
           return await _ClinicRepository.UpdateAsync(clinic) > 0;
        }

       
    }
}
