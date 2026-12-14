using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace KChait.Server.Data;

/// <summary>
/// Creates the DbContext for EF Core tooling without starting the web host.
/// Set KCHAIT_CONNECTION_STRING to override the local development default.
/// </summary>
public sealed class KChaitDbContextFactory : IDesignTimeDbContextFactory<KChaitDbContext>
{
    public KChaitDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("KCHAIT_CONNECTION_STRING")
            ?? "Server=(localdb)\\MSSQLLocalDB;Database=KChaitDB;Trusted_Connection=True;TrustServerCertificate=True;";

        var options = new DbContextOptionsBuilder<KChaitDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new KChaitDbContext(options);
    }
}
