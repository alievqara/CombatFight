using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CombatFight.Persistence;

public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<CombatFightDbContext>
{
    public CombatFightDbContext CreateDbContext(string[] args)
    {
        var connection = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? throw new InvalidOperationException("Set ConnectionStrings__DefaultConnection before running EF commands.");
        var options = new DbContextOptionsBuilder<CombatFightDbContext>().UseNpgsql(connection).Options;
        return new CombatFightDbContext(options);
    }
}