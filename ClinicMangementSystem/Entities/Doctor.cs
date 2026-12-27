using ClinicMangementSystem.Entities.Enums;

namespace ClinicMangementSystem.Entities
{
    public class Doctor:BaseEntity<int>
    {
        public string FullName {  get; set; }
        public string Phone { get; set; } 
        public string Email {  get; set; }
        public int YearsOfExperience {  get; set; }
        public Title title { get; set; }
        
        public Clinic clinic { get; set; }
        public int ClinicId{  get; set; }

        public ICollection<Appointment> Appointments { get; set; }
    }
}
