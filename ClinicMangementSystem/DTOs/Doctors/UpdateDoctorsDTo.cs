using ClinicMangementSystem.Entities.Enums;

namespace ClinicMangementSystem.DTOs.Doctors
{
    public class UpdateDoctorsDTo
    {
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int YearsOfExperience { get; set; }
        public string title { get; set; }
        public int ClinicId { get; set; }
    }
}
