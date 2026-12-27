
using ClinicMangementSystem.DTOs.Appointments;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;

namespace ClinicMangementSystem.Validators.AppointmentValidator
{
    public class Create_AppointmentValidator : AbstractValidator<CreateAppointmentDTo>
    {
        private static readonly int[] allowdurations = [15, 30, 45, 60];
        public Create_AppointmentValidator()
        {
            
            RuleFor(a => a.PatientId).GreaterThan(0);
            RuleFor(a => a.DoctorId).GreaterThan(0);
            RuleFor(a => a.StartTime).GreaterThan(_ => DateTime.Now)
                .WithMessage("Start time must be in the future");
            RuleFor(a => a.DurationMinutes).Must(d => allowdurations.Contains(d))
                .WithMessage("The Duration must be 15,30,45,60 ");

        }
    }
}
