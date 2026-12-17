using ClinicMangementSystem.Context;
using ClinicMangementSystem.DataSedding;
using Microsoft.EntityFrameworkCore;

namespace ClinicMangementSystem
{
    public static class PrpgramExtention
    {
        public static async Task<WebApplication>MigrationAsync(this WebApplication app)
        {
            using var scope=app.Services.CreateScope();
            var dbcontext=scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<ClinicDbContext>>();
            var pendings=(await dbcontext.Database.GetPendingMigrationsAsync()).ToList();
            if (pendings.Count > 0)
            {
                await dbcontext.Database.MigrateAsync();
                logger.LogInformation($"Applying {pendings.Count} pending Migrations ");

            }
            var Folderpath = Path.Combine(app.Environment.ContentRootPath, "DataSedding", "Files");
           await ClinicDataSeeder.SeedAsync(dbcontext,Folderpath ,logger);
            return app;
        }
    }
}
