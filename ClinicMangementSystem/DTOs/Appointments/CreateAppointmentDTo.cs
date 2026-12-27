namespace ClinicMangementSystem.DTOs.Appointments
{
    public class CreateAppointmentDTo
    {
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public DateTime StartTime { get; set; }
        public int DurationMinutes { get; set; }
    }
}
