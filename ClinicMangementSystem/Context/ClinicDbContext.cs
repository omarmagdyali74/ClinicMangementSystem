using ClinicMangementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace ClinicMangementSystem.Context
{
    public class ClinicDbContext(DbContextOptions<ClinicDbContext>options):DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        public DbSet<Clinic> Clinics { get; set; }
        public DbSet<Doctor> Doctors { get; set; } 
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
    }
    
}
