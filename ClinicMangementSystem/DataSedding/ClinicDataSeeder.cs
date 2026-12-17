using ClinicMangementSystem.Context;
using ClinicMangementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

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
                if (clinicDbContext.ChangeTracker.HasChanges())
                {
                    await clinicDbContext.SaveChangesAsync();
                    logger.LogInformation($"Seeding {clinics.Count} clinics");
                }
            }
        }
        private static List<T>LoadformJson<T>(string folderpath,string filename)
        {
            var fullpath=Path.Combine(folderpath,filename);
            if (!File.Exists(fullpath)) throw new FileNotFoundException(message: "File not found");
            var options=new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize <List<T>>(File.ReadAllText(fullpath),options) ?? [];
        }
    }
}
