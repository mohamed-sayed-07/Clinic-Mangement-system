using Clinic_Mangement_system.DTOs.ClinicsDto;

namespace Clinic_Mangement_system.Service.Contract
{
    public interface IClinicService
    {
        Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct);
        Task<ClinicDto?> GetByIDAsync(int id,CancellationToken ct);
        Task<ClinicDto> CreateAsync(CreateClinicDto createdto,CancellationToken ct);
        Task<bool> UpdateAsync(UpdateClinicDto updateClinicdto ,int id,CancellationToken ct);
        Task<bool> DeleteAsync(int id, CancellationToken ct);
        Task<bool> ChangeStatusAsync(int id, CancellationToken ct);
    }
}
