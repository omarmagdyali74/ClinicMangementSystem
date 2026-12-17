using ClinicMangementSystem.Entities;
using ClinicMangementSystem.Entities.Enums;

namespace ClinicMangementSystem.DTOs.Doctors
{
    public class DoctorDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int YearsOfExperience { get; set; }
        public String title { get; set; }
        public string clinicName { get; set; }
        public int ClinicId { get; set; }
    }
}
