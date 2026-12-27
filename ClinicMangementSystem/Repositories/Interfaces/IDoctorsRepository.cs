using ClinicMangementSystem.Context;
using ClinicMangementSystem.Entities;

namespace ClinicMangementSystem.Repositories.Interfaces
{
    public interface IDoctorsRepository:IGenericRepository<Doctor,int>
    {
        Task<IEnumerable< Doctor>> GetAllDoctorsWithClinc(CancellationToken ct=default);
        public  Task<Doctor> GetByIdWithClinicAsync(int Id, CancellationToken ct = default);
        public Task<Doctor> GetByIdWithAppointemntAsync(int Id, CancellationToken ct = default);


    }
}
