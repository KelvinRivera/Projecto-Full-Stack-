using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CEMS.Data;

/// <summary>
/// Design-time factory for `dotnet ef ... --context ApplicationDbContext` (Development SQLite file).
/// Without it, EF would resolve ApplicationDbContext through the application host, and outside
/// Development the host maps that service to the SQL Server context and its migrations.
/// </summary>
public class SqliteApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite("Data Source=cems.db")
            .Options;
        return new ApplicationDbContext(options);
    }
}
