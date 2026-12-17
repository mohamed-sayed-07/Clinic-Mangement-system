using Clinic_Mangement_system.Contexts;
using Clinic_Mangement_system.DTOs.DocorsDto;
using Clinic_Mangement_system.Entities;
using Clinic_Mangement_system.Repository.Contract;
using Microsoft.EntityFrameworkCore;

namespace Clinic_Mangement_system.Repository.Class
{
    public class DoctorsRepository : IDoctorRepository
    {
        private readonly ClinicDbContext _clinicDbContext;

        public DoctorsRepository(ClinicDbContext clinicDbContext)
        {
            _clinicDbContext = clinicDbContext;
        }

        public async Task<IEnumerable<DoctorDto>> GetAllDoctorsWithClinicNameAsync(CancellationToken ct)
        {
            return await _clinicDbContext.Doctors.AsNoTracking().Select(d=>new DoctorDto
            {
                Id=d.Id,
                FullName = d.FullName,
                Email=d.Email,
                Phone=d.Phone,
                Title=d.title.ToString(),
                YearsOfExperience=d.YearsOfExperience,
                ClinicName=d.clinic.Name,
            })
                .ToListAsync();
        }

        public async Task<DoctorDto?> GetDoctorbyID(int id, CancellationToken ct)
        {
           return await _clinicDbContext.Doctors.AsNoTracking().Where(d => d.Id == id)
        .Select(d => new DoctorDto
        {
            Id = d.Id,
            FullName = d.FullName,
            Email = d.Email,
            Phone = d.Phone,
            Title = d.title.ToString(),
            YearsOfExperience = d.YearsOfExperience,
            ClinicName = d.clinic.Name
        })
        .FirstOrDefaultAsync();
        }
    }
}
