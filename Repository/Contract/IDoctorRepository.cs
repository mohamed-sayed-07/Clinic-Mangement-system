using Clinic_Mangement_system.DTOs.DocorsDto;
using Clinic_Mangement_system.Entities;

namespace Clinic_Mangement_system.Repository.Contract
{
    public interface IDoctorRepository
    {
        Task<IEnumerable<DoctorDto>> GetAllDoctorsWithClinicNameAsync(CancellationToken ct);
        Task<DoctorDto?> GetDoctorbyID(int id,CancellationToken ct);

    }
}
