using ClinicMangementSystem.DTOs.Appointments;

namespace ClinicMangementSystem.Services.Interfaces
{
    public interface IAppointmentService
    {
        Task<IEnumerable<AppointmentDTo>> SearchAsync(int? DoctorId, DateOnly ?date, CancellationToken ct = default);
        Task<AppointmentDTo> GetByIdAsync(int id,CancellationToken ct = default);
        Task<AppointmentDTo> CreateAsync(CreateAppointmentDTo createAppointment, CancellationToken ct = default);
        Task<bool> CancelAsync(int id, CancellationToken ct = default);
    }
}
