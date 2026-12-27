using ClinicMangementSystem.Context;
using ClinicMangementSystem.Entities;
using ClinicMangementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicMangementSystem.Repositories.Classes
{
    public class DoctorsRepository(ClinicDbContext context)
     : GenericRepository<Doctor, int>(context), IDoctorsRepository
    {
      

        async Task<IEnumerable< Doctor>> IDoctorsRepository.GetAllDoctorsWithClinc(CancellationToken ct)
        {
          return  await context.Doctors.AsNoTracking().Include(d => d.clinic).ToListAsync(ct);
        }
        public async Task<Doctor> GetByIdWithClinicAsync(int Id, CancellationToken ct = default)
        {
            return await context.Doctors.Include(d=>d.clinic).FirstOrDefaultAsync(d=>d.Id==Id, ct);
        }

        public async Task<Doctor> GetByIdWithAppointemntAsync(int Id, CancellationToken ct = default)
        {
            return await context.Doctors.Include(d => d.Appointments).FirstOrDefaultAsync(d => d.Id == Id, ct);

        }
    }
}
