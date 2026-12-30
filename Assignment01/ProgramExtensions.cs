using Assignment04.Contexts;
using Assignment04.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace Assignment04
{
    public static class ProgramExtensions
    { 
        public static async Task<WebApplication> MigrateAndSeedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<ClinicDbContext>>();

            var pendings = (await context.Database.GetPendingMigrationsAsync()).ToList();

            if(pendings.Count > 0)
            {
                logger.LogInformation($"Applying {pendings.Count} pending migrations");
                await context.Database.MigrateAsync();
            }

            var folderPath = Path.Combine(app.Environment.ContentRootPath, "DataSeeding", "Files");

            await ClinicDataSeeder.SeedAsync(context, folderPath, logger);

            return app;
        }
    }
}
