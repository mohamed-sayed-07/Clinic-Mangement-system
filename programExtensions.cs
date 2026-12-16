using Clinic_Mangement_system.Contexts;
using Clinic_Mangement_system.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace Clinic_Mangement_system
{
    public static class programExtensions
    {
        public static async Task<WebApplication> MigrateandSeedAsync(this WebApplication app)
        {
            using var scope=app.Services.CreateScope();
            var dbContext=scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
            var logger =scope.ServiceProvider.GetRequiredService<ILogger<ClinicDbContext>>();
            //List of all migration not have apply
            var PendingMigration =( await dbContext.Database.GetPendingMigrationsAsync()).ToList();
            if (PendingMigration.Count > 0)
            {
                logger.LogInformation($"Applying{PendingMigration.Count}Pending Migration");
                await dbContext.Database.MigrateAsync();
            }
            var folderpath = Path.Combine(app.Environment.ContentRootPath,"DataSeeding","Files");
            await ClinicDataSeeder.SeedAsync(dbContext, folderpath, logger);
            return app;
        }
    }
}
