using ClinicMangementSystem.Entities.Enums;

namespace ClinicMangementSystem.DTOs.Doctors
{
    public class UpdateDoctorsDTo
    {
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int YearsOfExperience { get; set; }
        public Title title { get; set; }
        public int ClinicId { get; set; }
    }
}
