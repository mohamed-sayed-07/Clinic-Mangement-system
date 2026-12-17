using AutoMapper;
using Clinic_Mangement_system.DTOs.ClinicsDto;
using Clinic_Mangement_system.DTOs.DocorsDto;
using Clinic_Mangement_system.Entities;
using Clinic_Mangement_system.Repository.Contract;
using Clinic_Mangement_system.Service.Contract;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Clinic_Mangement_system.Service.Class
{
    public class DoctorService : IDoctorService
    {
        private IGenericRepository<Doctors, int> _GenreicRepository { get; }
        private IMapper _Mapper { get; }
        private IDoctorRepository _DoctorRepository { get; }

        public DoctorService(IGenericRepository<Doctors,int> genreicRepository,IMapper mapper,IDoctorRepository doctorRepository) 
        {
            _GenreicRepository = genreicRepository;
            _Mapper = mapper;
            _DoctorRepository = doctorRepository;
        }

        public async Task<IEnumerable<DoctorDto>> GetAllDoctorsWithClinicName(CancellationToken ct)
        {
            return await _DoctorRepository.GetAllDoctorsWithClinicNameAsync(ct);
        }

        public async Task<DoctorDto?> GetByIDAsync(int id, CancellationToken ct)
        {
            return await _DoctorRepository.GetDoctorbyID(id,ct);
        }
        public async Task<bool>AddDoctor(CreateDoctorDto createDoctor ,CancellationToken ct)
        {
            var clinic = _Mapper.Map<Doctors>(createDoctor);

            return await _GenreicRepository.AddAsync(clinic, ct)>0;  
        }
        public async Task<bool> UpdateAsync(UpdateDoctorDto updateDoctor, int id, CancellationToken ct)
        {
            var Doctor = await _GenreicRepository.GetByIdAsync(id, ct);
            if (Doctor == null)
            {
                return false;
            }
            _Mapper.Map(updateDoctor, Doctor);
            return await _GenreicRepository.UpdateAsync(Doctor, ct)>0;
        }
        public async Task<bool> DeleteAsync(int id, CancellationToken ct)
        {
            var Doctor = await _GenreicRepository.GetByIdAsync(id, ct);
            if (Doctor is null)
                return false;
            return await _GenreicRepository.DeleteAsync(Doctor,ct) > 0;
        }
    }
}
