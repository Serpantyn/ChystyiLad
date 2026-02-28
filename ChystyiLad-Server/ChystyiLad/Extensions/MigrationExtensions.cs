using ChystyiLad.Data;
using Microsoft.EntityFrameworkCore;

namespace ChystyiLad.Extensions
{
    public static class MigrationExtensions
    {
        public static async Task ApplyMigrations(this WebApplication app)
        {
            var logger = app.Services.GetRequiredService<ILogger<Program>>();
            try
            {
                using (var scope = app.Services.CreateScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<ChystyiLadContext>();
                    await db.Database.MigrateAsync();
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occured during startup migration");
            }
        }
    }
}
