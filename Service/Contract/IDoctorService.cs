using Clinic_Mangement_system.DTOs.ClinicsDto;
using Clinic_Mangement_system.DTOs.DocorsDto;

namespace Clinic_Mangement_system.Service.Contract
{
    public interface IDoctorService
    {
        Task<IEnumerable<DoctorDto>> GetAllDoctorsWithClinicName(CancellationToken ct);
        Task<DoctorDto?> GetByIDAsync(int id, CancellationToken ct);
        Task<bool> AddDoctor(CreateDoctorDto createDoctor, CancellationToken ct);
        Task<bool> UpdateAsync(UpdateDoctorDto updateDoctorcdto, int id, CancellationToken ct);
        Task<bool> DeleteAsync(int id, CancellationToken ct);

    }
}
