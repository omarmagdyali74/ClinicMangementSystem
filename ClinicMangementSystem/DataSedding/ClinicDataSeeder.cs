using ClinicMangementSystem.Context;
using ClinicMangementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ClinicMangementSystem.DataSedding
{
    public static class ClinicDataSeeder
    {
        public static async Task SeedAsync(ClinicDbContext clinicDbContext,string folderpath,ILogger logger,CancellationToken ct = default)
        {
            if(! await clinicDbContext.Clinics.AnyAsync())
            {
               var clinics= LoadformJson<Clinic>(folderpath, "clinics.json");
                clinicDbContext.AddRange(clinics);
                logger.LogInformation($"Seeding {clinics.Count} clinics");
                
            }
            if (!await clinicDbContext.Doctors.AnyAsync())
            {
                var doctors = LoadformJson<Doctor>(folderpath, "doctors.json");
                clinicDbContext.AddRange(doctors);
               
                    logger.LogInformation($"Seeding {doctors.Count} Doctors");
                
            }
            if (!await clinicDbContext.Patients.AnyAsync())
            {
                var patients = LoadformJson<Patient>(folderpath, "patients.json");
                clinicDbContext.AddRange(patients);
                
                    logger.LogInformation($"Seeding {patients.Count} patients");
                
            }
            if (clinicDbContext.ChangeTracker.HasChanges())
            {
                await clinicDbContext.SaveChangesAsync(ct);
            }
        }
        private static List<T>LoadformJson<T>(string folderpath,string filename)
        {
            var fullpath=Path.Combine(folderpath,filename);
            if (!File.Exists(fullpath)) throw new FileNotFoundException(message: "File not found");
            var options=new JsonSerializerOptions() { PropertyNameCaseInsensitive = true ,Converters = { new JsonStringEnumConverter() }
            };
            return JsonSerializer.Deserialize <List<T>>(File.ReadAllText(fullpath),options) ?? [];
        }
    }
}
