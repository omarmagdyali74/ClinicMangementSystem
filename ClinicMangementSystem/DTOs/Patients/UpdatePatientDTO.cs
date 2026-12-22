namespace ClinicMangementSystem.DTOs.Patients
{
    public class UpdatePatientDTO
    {
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string? Email { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string Gender { get; set; }
    }
}
