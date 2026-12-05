using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CEMS.Data;

/// <summary>
/// SQL Server / Azure SQL variant of <see cref="ApplicationDbContext"/>. It has the same model but its
/// own migration set in Migrations/SqlServer, because the original migrations were generated for SQLite
/// (TEXT keys, SQLite autoincrement) and cannot create a valid SQL Server schema.
///
/// Development keeps SQLite + the original migrations. Tests and the Azure deployment use this context.
/// </summary>
public class SqlServerApplicationDbContext : ApplicationDbContext
{
    public SqlServerApplicationDbContext(DbContextOptions<SqlServerApplicationDbContext> options)
        : base(options)
    {
    }
}

/// <summary>
/// Design-time factory used only by `dotnet ef ... --context SqlServerApplicationDbContext`.
/// Generating migrations or an idempotent script does not open a connection. Commands that do connect
/// (database update, bundle execution) read ConnectionStrings__DefaultConnection from the environment.
/// </summary>
public class SqlServerApplicationDbContextFactory : IDesignTimeDbContextFactory<SqlServerApplicationDbContext>
{
    private const string PlaceholderConnection =
        "Server=(localdb)\\MSSQLLocalDB;Database=CemsDesignTime;Integrated Security=True;TrustServerCertificate=True";

    public SqlServerApplicationDbContext CreateDbContext(string[] args)
    {
        var connection = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
        var options = new DbContextOptionsBuilder<SqlServerApplicationDbContext>()
            .UseSqlServer(string.IsNullOrWhiteSpace(connection) ? PlaceholderConnection : connection)
            .Options;
        return new SqlServerApplicationDbContext(options);
    }
}
