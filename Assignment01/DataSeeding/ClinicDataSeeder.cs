using Assignment04.Contexts;
using Assignment04.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Assignment04.DataSeeding
{
    public class ClinicDataSeeder
    {
        public static async Task SeedAsync(ClinicDbContext context,string folderPath, ILogger logger, CancellationToken ct = default)
        {
            if (!await context.Clinics.AnyAsync())
            {
                var clinics = LoadFromJson<Clinic>(folderPath, "clinics.json");
                context.Clinics.AddRange(clinics);  
                if(clinics.Count > 0)
                {
                    logger.LogInformation($"Seeded {clinics.Count} Clinic");
                }
            }
            if (!await context.Doctors.AnyAsync())
            {
                var doctors = LoadFromJson<Doctor>(folderPath, "doctors.json");
                context.Doctors.AddRange(doctors);
                if (doctors.Count > 0)
                {
                    logger.LogInformation($"Seeded {doctors.Count} doctor");
                }
            }
            if (!await context.Patients.AnyAsync())
            {
                var patients = LoadFromJson<Patient>(folderPath, "patients.json");
                context.Patients.AddRange(patients);
                if (patients.Count > 0)
                {
                    logger.LogInformation($"Seeded {patients.Count} patient");
                }
            }

            if (context.ChangeTracker.HasChanges())
            {
                await context.SaveChangesAsync(ct);
            } 
        }

        public static List<T> LoadFromJson<T>(string folderPath, string fileName)
        {
            var fullPath = Path.Combine(folderPath, fileName);
            if (!File.Exists(fullPath)) throw new FileNotFoundException($"There is no file in this path : {fullPath}");

            var options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(fullPath), options) ?? [];
        }
    }
}
