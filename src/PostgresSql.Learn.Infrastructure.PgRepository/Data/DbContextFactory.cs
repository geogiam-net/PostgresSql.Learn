using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PostgresSql.Learn.Infrastructure.PostgreSqlRepository.Data;

public sealed class DbContextFactory : IDesignTimeDbContextFactory<DbContextPgLearn>
{
    public DbContextPgLearn CreateDbContext(string[] args)
    {
        var builder = new DbContextOptionsBuilder<DbContextPgLearn>();
        builder.UseNpgsql();
        var options = builder.UseSnakeCaseNamingConvention().Options;
        return new DbContextPgLearn(options);
    }
}
