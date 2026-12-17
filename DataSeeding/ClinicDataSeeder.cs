
using Clinic_Mangement_system.Contexts;
using Clinic_Mangement_system.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

public static class ClinicDataSeeder
{
    public static async Task SeedAsync(
        ClinicDbContext dbContext,
        string folderPath,
        ILogger logger)
    {
        try
        {
            if (!await dbContext.Clinics.AnyAsync())
            {
                var clinics = LoadFromJson<Clinics>(
                    folderPath,
                    "clinics.json");

                dbContext.AddRange(clinics);

                if (dbContext.ChangeTracker.HasChanges())
                {
                    await dbContext.SaveChangesAsync();

                    logger.LogInformation("Clinics Seeded Successfully");
                }
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error While Seeding Clinics");
        }
    }

    private static List<T> LoadFromJson<T>(
        string folderPath,
        string filename)
    {
        var fullPath = Path.Combine(folderPath, filename);

        if (!File.Exists(fullPath))
        {
            throw new FileNotFoundException(
                $"Seed File Not Found: {fullPath}");
        }

        var options = new JsonSerializerOptions()
        {
            PropertyNameCaseInsensitive = true
        };

        return JsonSerializer.Deserialize<List<T>>(
            File.ReadAllText(fullPath), options) ?? [];
    }
}
