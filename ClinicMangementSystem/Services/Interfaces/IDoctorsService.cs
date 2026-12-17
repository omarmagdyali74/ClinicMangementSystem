using ClinicMangementSystem.DTOs.Doctors;

namespace ClinicMangementSystem.Services.Interfaces
{
    public interface IDoctorsService
    {
        Task<IEnumerable<DoctorDto>>GetAllAsync(CancellationToken ct = default);
        Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<DoctorDto?>CreateAsync(CreateDoctorDTo doctorDTo, CancellationToken ct = default);
        Task<bool> UpdateAsync(int id, UpdateDoctorsDTo doctorsDTo, CancellationToken ct = default);
        Task<bool>DeleteAsync(int id, CancellationToken ct = default);
    }
}
