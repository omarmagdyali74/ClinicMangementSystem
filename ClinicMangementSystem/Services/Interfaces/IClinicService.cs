using ClinicMangementSystem.DTOs.Clinics;

namespace ClinicMangementSystem.Services.Interfaces
{
    public interface IClinicService
    {
        Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default);
        Task<ClinicDto?>GetByIdAsync(int id, CancellationToken ct = default);
        Task<ClinicDto?> CreateAsync(CreateClinicDTo dTo, CancellationToken ct = default);
        Task<bool> UpdateAsync(int id, UpdateClinicDTo dTo, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id,  CancellationToken ct = default);
        Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDTo dTo, CancellationToken ct = default);



    }
}
