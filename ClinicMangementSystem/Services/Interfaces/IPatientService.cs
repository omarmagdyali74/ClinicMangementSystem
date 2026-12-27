using ClinicMangementSystem.DTOs.Appointments;
using ClinicMangementSystem.DTOs.Doctors;
using ClinicMangementSystem.DTOs.Patients;

namespace ClinicMangementSystem.Services.Interfaces
{
    public interface IPatientService
    {
        Task<IEnumerable<PatientDTO>> GetAllAsync(CancellationToken ct = default);
        Task<PatientDTO?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<AppointmentDTo>>GetAppointmentPatient(int id, CancellationToken ct = default);
        Task<PatientDTO?> CreateAsync(CreatePatientDTO PatientDTo, CancellationToken ct = default);
        Task<bool> UpdateAsync(int id, UpdatePatientDTO PatientDTo , CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);

    }
}
