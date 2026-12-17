using AutoMapper;
using ClinicMangementSystem.DTOs.Clinics;
using ClinicMangementSystem.Entities;
using ClinicMangementSystem.Repositories.Classes;
using ClinicMangementSystem.Repositories.Interfaces;
using ClinicMangementSystem.Services.Interfaces;

namespace ClinicMangementSystem.Services.Classes
{
    public class ClinicService(IGenericRepository<Clinic,int> repository, IMapper mapper) : IClinicService
    {
        public async Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default)
        {
          var clinics= await repository.GetALLAsync(ct);
           var res= mapper.Map<IEnumerable< ClinicDto>>(clinics);
            return res;
        }
        public async Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var clinic=await repository.GetByIdAsync(id, ct);
            return mapper.Map<ClinicDto?>(clinic);
        }
        public async Task<ClinicDto?> CreateAsync(CreateClinicDTo dTo, CancellationToken ct = default)
        {
            var clinic = mapper.Map<Clinic>(dTo);
           await repository.AddAsync(clinic, ct);
            return mapper.Map<ClinicDto>(clinic);

        }

        public async Task<bool> UpdateAsync(int id, UpdateClinicDTo dTo, CancellationToken ct = default)
        {
            var clinic=await repository.GetByIdAsync(id, ct);
            if (clinic is null) return false;
            mapper.Map(dTo, clinic);
            return await repository.UpdateAsync (clinic,ct)>0;
        }
        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var clinic = await repository.GetByIdAsync(id, ct);
            if(clinic is null) return false;
           return await repository.DeleteAsync(clinic,ct)>0;
        }
        public async Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDTo dTo, CancellationToken ct = default)
        {
            var clinic = await repository.GetByIdAsync(id, ct);
            if (clinic is null) return false;
           clinic.IsActive=dTo.IsActive;
            return await repository.UpdateAsync(clinic,ct)>0;
        }




    }
}
