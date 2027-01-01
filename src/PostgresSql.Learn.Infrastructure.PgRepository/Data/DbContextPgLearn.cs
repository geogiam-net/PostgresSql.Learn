using Microsoft.EntityFrameworkCore;
using PostgresSql.Learn.Domain.Entities;
using PostgresSql.Learn.Domain.Entities.Bases;
using PostgresSql.Learn.Domain.Enums;


namespace PostgresSql.Learn.Infrastructure.PostgreSqlRepository.Data;

public sealed class DbContextPgLearn(DbContextOptions<DbContextPgLearn> options) : DbContext(options)
{
    private const string UsernameCollation = "case_insensitive";


    protected override void OnModelCreating(ModelBuilder b)
    {
        b.HasCollation(UsernameCollation, "und-u-ks-level2", "icu", deterministic: false);

        base.OnModelCreating(b);
    }
}
