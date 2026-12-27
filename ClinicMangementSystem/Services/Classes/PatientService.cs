using AutoMapper;
using ClinicMangementSystem.DTOs.Appointments;
using ClinicMangementSystem.DTOs.Patients;
using ClinicMangementSystem.Entities;
using ClinicMangementSystem.Exeptions;
using ClinicMangementSystem.Repositories.Interfaces;
using ClinicMangementSystem.Services.Interfaces;

namespace ClinicMangementSystem.Services.Classes
{
    public class PatientService(IGenericRepository<Patient,int>repository,IMapper mapper,IAppointmentRepository appointmentRepository) : IPatientService
    {
        public async Task<IEnumerable<PatientDTO>> GetAllAsync(CancellationToken ct = default)
        {
          var patients = await repository.GetALLAsync(ct);
            var res = mapper.Map<IEnumerable<PatientDTO>>(patients);
            return res; 
        }

        public async Task<PatientDTO?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var patient =await repository.GetByIdAsync(id, ct);
            if (patient is null) return null;
            
            return mapper.Map<PatientDTO>(patient);
        }
       
        public async Task<PatientDTO?> CreateAsync(CreatePatientDTO PatientDTo, CancellationToken ct = default)
        {
            var res = await repository.AnyAsync(p => p.Phone == PatientDTo.Phone, ct);
            if (res) throw new ConflictException("Patient with the same phone number already exists.") ;
            var patient = mapper.Map<Patient>(PatientDTo);
           await repository.AddAsync(patient, ct);
            return mapper.Map<PatientDTO>(patient);
        }

        public async Task<bool> UpdateAsync(int id, UpdatePatientDTO PatientDTo, CancellationToken ct = default)
        {
            var patient =await repository.GetByIdAsync(id, ct);
            if (patient is null) return false;
            var check = await repository.AnyAsync(p => p.Phone == PatientDTo.Phone && p.Id != id, ct);
            if (check) throw new ConflictException("Patient with the same phone number already exists.");
            mapper.Map(PatientDTo, patient);
            var res= await repository.UpdateAsync(patient, ct);
            return res>0;
        }
        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var patient =await repository.GetByIdAsync(id, ct);
            if (patient is null) return false;
            var appointment =await appointmentRepository.GetPatientAppointmentAsync(patient.Id, ct);
            if(appointment.Any())return false;
           var res= await repository.DeleteAsync(patient, ct);
            return res>0;
        }

        public async Task<IEnumerable< AppointmentDTo>> GetAppointmentPatient(int id, CancellationToken ct = default)
        {
            var appo =await appointmentRepository.GetPatientAppointmentAsync(id, ct);
            return mapper.Map<IEnumerable<AppointmentDTo>>(appo);

        }
    }
}
