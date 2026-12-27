using AutoMapper;
using ClinicMangementSystem.DTOs.Appointments;
using ClinicMangementSystem.Entities;
using ClinicMangementSystem.Entities.Enums;
using ClinicMangementSystem.Exeptions;
using ClinicMangementSystem.Repositories.Interfaces;
using ClinicMangementSystem.Services.Interfaces;

namespace ClinicMangementSystem.Services.Classes
{
    public class AppointmentService
        (
        IAppointmentRepository _appointmentRepository,
        IDoctorsRepository doctorsRepository,
        IGenericRepository<Patient,int>genericRepository,
        IMapper mapper
        ) : IAppointmentService
    {
        public async Task<IEnumerable<AppointmentDTo>> SearchAsync(int? DoctorId, DateOnly? date, CancellationToken ct = default)
        {
            var appointment=await _appointmentRepository.SearchAsync(DoctorId, date, ct);
           return mapper.Map<IEnumerable< AppointmentDTo>>(appointment);
        }
        public async Task<AppointmentDTo> GetByIdAsync(int id, CancellationToken ct = default)
        {
          var appointment=await _appointmentRepository.GetByIdWithDetailsAsync(id, ct);
            if (appointment is null) throw new NotFoundExcpetion("Appointment not found");
           return mapper.Map<AppointmentDTo>(appointment);


        }
        public async Task<AppointmentDTo> CreateAsync(CreateAppointmentDTo createAppointment, CancellationToken ct = default)
        {
            
            var doctor =await doctorsRepository.GetByIdWithClinicAsync(createAppointment.DoctorId, ct);
            if (doctor is null) throw new BadReuestException("Doctor not found");
            if(!doctor.clinic.IsActive) throw new BadReuestException("Clinic is not active");
            if(!await genericRepository.AnyAsync(p=>p.Id==createAppointment.PatientId,ct)) throw new BadReuestException("Patient not found");
            var end = createAppointment.StartTime.AddMinutes(createAppointment.DurationMinutes);
            if (await _appointmentRepository.HasDoctorOverlapAsync(createAppointment.DoctorId, createAppointment.StartTime, end,ct))
                throw new ConflictException("Doctor has appointment in this time");
            if (await _appointmentRepository.HasPatientOverlapAsync(createAppointment.PatientId, createAppointment.StartTime, end, ct))
                throw new ConflictException("Patient has appointment in this time");
            var appo=mapper.Map<Appointment>(createAppointment);
            await _appointmentRepository.AddAsync(appo);
            return mapper.Map<AppointmentDTo>(appo);
        }
        public async Task<bool> CancelAsync(int id, CancellationToken ct = default)
        {
            var appointment = await _appointmentRepository.GetByIdWithDetailsAsync(id, ct);
            if (appointment is null) throw new NotFoundExcpetion("Appointment not found");
            if (appointment.Status != AppointmentStatus.Scheduled)
                throw new ConflictException($"this appoointment is already {appointment.Status} and can't be caceled");
            if (appointment.StartTime <= DateTime.Now)
                throw new ConflictException($"this appoointment is already Started and can't be cancled");
            appointment.Status=AppointmentStatus.Cancelled;
            await _appointmentRepository.UpdateAsync(appointment,ct);
            return true;
        }



    }
}
