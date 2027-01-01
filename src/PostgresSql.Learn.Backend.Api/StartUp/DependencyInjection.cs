using PostgresSql.Learn.Api.Services;
using PostgresSql.Learn.Application.Interfaces;
using PostgresSql.Learn.Infrastructure.PostgreSqlRepository.Data;
using Microsoft.EntityFrameworkCore;

namespace PostgresSql.Learn.Api.Startup;

public static class DependencyInjection
{
    public const string DatabaseConnectionName = "PgLearnDB";

    public static void AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(DatabaseConnectionName);

        services.AddDbContext<DbContextPgLearn>(options => 
            options.UseNpgsql(connectionString, npgsqlOptions =>
            {
                npgsqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(30),
                    errorCodesToAdd: null);
            }).UseSnakeCaseNamingConvention());
    }

    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        return services;
    }

    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IDateTimeProvider, DateTimeProvider>();

        return services;
    }
}
