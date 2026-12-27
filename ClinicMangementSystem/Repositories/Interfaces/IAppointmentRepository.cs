using ClinicMangementSystem.Entities;
using System.Linq.Expressions;

namespace ClinicMangementSystem.Repositories.Interfaces
{
    public interface IAppointmentRepository:IGenericRepository<Appointment,int>
    {
        public Task<IEnumerable<Appointment>> SearchAsync(int? doctorId, DateOnly? date, CancellationToken ct = default);
        public Task<Appointment?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default);
        public Task<bool> HasDoctorOverlapAsync(int doctoriId, DateTime startdate, DateTime enddate,CancellationToken ct=default);
        public Task<bool> HasPatientOverlapAsync(int paientId, DateTime startdate, DateTime enddate, CancellationToken ct = default);
        Task<IEnumerable<Appointment>> GetPatientAppointmentAsync(int patientId, CancellationToken ct = default);

    }
}
