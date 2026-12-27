using ClinicMangementSystem.Context;
using ClinicMangementSystem.Entities;
using ClinicMangementSystem.Entities.Enums;
using ClinicMangementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Xml.Linq;

namespace ClinicMangementSystem.Repositories.Classes
{
    public class AppointmentRepository(ClinicDbContext dbcontext) : GenericRepository<Appointment, int>(dbcontext), IAppointmentRepository
    {
        public async Task<Appointment?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default)
        {
          return await  dbcontext.Appointments.Include(a=>a.Doctor).ThenInclude(d=>d.clinic).Include(a=>a.Patient).FirstOrDefaultAsync(a=>a.Id==id, ct);
        }


        public async Task<IEnumerable<Appointment>> SearchAsync(int? doctorId, DateOnly? date, CancellationToken ct = default)
        {
            var query= dbcontext.Appointments.Include(a => a.Doctor).ThenInclude(d => d.clinic).AsNoTracking();
            if(doctorId is not null)
            {
                query = query.Where(a => a.DoctorId == doctorId);
            }
            if(date is not null)
            {
                query = query.Where(a => a.StartTime >= date.Value.ToDateTime(TimeOnly.MinValue)
                && a.StartTime< date.Value.ToDateTime(TimeOnly.MinValue).AddDays(1));
            }
            return await query.OrderBy(a=>a.StartTime).ToListAsync();
        }
        public async Task<bool> HasDoctorOverlapAsync(int doctoriId, DateTime startdate, DateTime enddate, CancellationToken ct = default)
        {
            var res =await dbcontext.Appointments.AnyAsync(a => a.DoctorId == doctoriId
            && a.Status == AppointmentStatus.Scheduled
            && startdate < a.EndTime
            && a.StartTime < enddate,ct);
            return res;

        }

        public async Task<bool> HasPatientOverlapAsync(int paientId, DateTime startdate, DateTime enddate, CancellationToken ct = default)
        {
            var res = await dbcontext.Appointments.AnyAsync(a => a.PatientId == paientId
            && a.Status == AppointmentStatus.Scheduled
            && startdate < a.EndTime
            && a.StartTime < enddate, ct
            );
            return res;
        }

        public async Task<IEnumerable<Appointment>> GetPatientAppointmentAsync(int patientId, CancellationToken ct = default)
        {
            var appo = await dbcontext.Appointments.ToListAsync();
            var query=appo.Where(a=>a.PatientId == patientId);
            return query.ToList();
        }
    }
}
