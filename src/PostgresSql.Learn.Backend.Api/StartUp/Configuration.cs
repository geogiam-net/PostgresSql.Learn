using PostgresSql.Learn.Infrastructure.PostgreSqlRepository.Data;
using Microsoft.EntityFrameworkCore;

namespace PostgresSql.Learn.Api.Startup;

public static class Configuration
{
    public static async Task RunDatabaseMigrations(this WebApplication app)
    {
        try
        {
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<DbContextPgLearn>();
            var migrateOnStartup = app.Configuration.GetValue("Database:EnsureCreatedOnStartup", true);

            if (migrateOnStartup)
            {
                app.Logger.LogInformation("Database migration starting.");
                await db.Database.MigrateAsync();
                app.Logger.LogInformation("Database migration completed.");
            }

        }
        catch (Exception ex)
        {
            app.Logger.LogCritical(ex, "Archivero startup failed during database migration or authentication seed.");
            throw;
        }
    }
}