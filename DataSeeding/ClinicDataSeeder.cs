using Clinic_Mangement_system.Contexts;
using Clinic_Mangement_system.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Clinic_Mangement_system.DataSeeding
{
    public static class ClinicDataSeeder
    {
        public static async Task SeedAsync(ClinicDbContext dbContext,string folderPath,ILogger logger)
        {
            try
            {
                if (await dbContext.Clinics.AnyAsync())
                {
                    var clinic = LoadFromJson<Clinics>(folderPath, "clinics .json");
                    dbContext.AddRange(clinic);
                    if (dbContext.ChangeTracker.HasChanges())
                    {
                        await dbContext.SaveChangesAsync();
                        logger.LogInformation("");
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message);
            }
        }
        private static List<T> LoadFromJson<T>(string folderpath,string filename)
        {
            var FullPath = Path.Combine(folderpath, filename);
            if (File.Exists(FullPath))
            {
                throw new FileNotFoundException($"Seed File Not Found:{FullPath}");

            }
            var options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };
           return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(FullPath), options) ??[];
        }
    }
}
