using AutoMapper;
using ClinicMangementSystem.DTOs.Doctors;
using ClinicMangementSystem.Entities;
using ClinicMangementSystem.Repositories.Interfaces;
using ClinicMangementSystem.Services.Interfaces;

namespace ClinicMangementSystem.Services.Classes
{
    public class DoctorsService(IDoctorsRepository Repository,IMapper mapper ) : IDoctorsService
    {
        public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
        {
            var doctors= await Repository.GetAllDoctorsWithClinc(ct);
           var dto=  mapper.Map<IEnumerable< DoctorDto>>(doctors);
            return dto;
        }
        public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor=await Repository.GetByIdWithClinicAsync(id, ct);
            var dto = mapper.Map<DoctorDto>(doctor);
            return dto;

        }

        public async Task<DoctorDto?> CreateAsync(CreateDoctorDTo doctorDTo, CancellationToken ct = default)
        {
            var doctor = mapper.Map<Doctor>(doctorDTo);
           await Repository.AddAsync(doctor, ct);
            return mapper.Map<DoctorDto>(doctor);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var doctor=await Repository.GetByIdWithAppointemntAsync(id, ct);
            if (doctor == null) return false;
            if(doctor.Appointments.Any()) return false;
          return await Repository.DeleteAsync(doctor,ct)>0;

        }


        public async Task<bool> UpdateAsync(int id, UpdateDoctorsDTo doctorsDTo, CancellationToken ct = default)
        {
            var doctor = await Repository.GetByIdAsync(id, ct);
            if(doctor== null) return false;
            mapper.Map(doctorsDTo, doctor);
           return await Repository.UpdateAsync(doctor, ct)>0;
        }
    }
}
