using ClinicMangementSystem.DTOs.Patients;
using FluentValidation;

namespace ClinicMangementSystem.Validators.Patients
{
    public class UpdatePatientDtoValidator : AbstractValidator<UpdatePatientDTO>
    {
        public UpdatePatientDtoValidator()
        {

            RuleFor(p => p.FullName).NotEmpty().Length(3, 100).WithMessage("Full name must be between 3 and 100");
            RuleFor(p => p.Phone).NotEmpty().Matches(@"^(10 | 11 | 12 | 15)\d{ 8}$")
                .WithMessage("Enrer a valid egyption mobile number ");
            RuleFor(p => p.Email).EmailAddress().When(p => string.IsNullOrWhiteSpace(p.Email));
            RuleFor(p => p.DateOfBirth).LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.Now))
                .WithMessage("Enter Valid Date of birth");

        }
    }
}
