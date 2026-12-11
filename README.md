# Campus Events Management System (CEMS)

CEMS is a server-rendered ASP.NET Core MVC/Razor application with Identity, EF Core,
project-owned CSS, and an xUnit test project.

## Repository layout

- `CEMS/`: MVC application (`CEMS.csproj`, `net8.0`, namespace `CEMS`)
- `CEMS.Tests/`: relational and authenticated HTTP tests (SQL Server fixture)
- `docs/Project1-Traceability.md`: requirements and acceptance record (Phases 8–9 and final view)
- `docs/traceability.md`, `docs/phase-03-traceability.md`: earlier phase records
- `docs/Production-Readiness.md`, `docs/Operations-SOP.md`, `docs/Recovery-and-Incident-Response.md`: deployment records
- `.github/workflows/`, `infrastructure/`, `deploy/sql/`: CI/CD, IaC and SQL scripts

## Prerequisites

- .NET SDK 8.0.x (recorded: 8.0.427; check with `dotnet --info`)
- EF Core tools (`dotnet tool restore` uses `.config/dotnet-tools.json`; check with `dotnet ef --version`)
- Development database: SQLite file `CEMS/cems.db` (no server needed)
- Tests: SQL Server LocalDB `(localdb)\MSSQLLocalDB`, or set `CEMS_TEST_SQLSERVER` to an authorized
  disposable server connection string whose catalog is `master`. Each test creates and drops its own
  GUID-named database.

## Development configuration

Seed accounts come from user secrets (never commit them). From `CEMS/`:

```cmd
dotnet user-secrets set "SeedAccounts:Organizer:Email" "<organizer email>"
dotnet user-secrets set "SeedAccounts:Organizer:Password" "<password>"
dotnet user-secrets set "SeedAccounts:Administrator:Email" "<administrator email>"
dotnet user-secrets set "SeedAccounts:Administrator:Password" "<password>"
```

`appsettings.Development.json` sets `ConnectionStrings:DefaultConnection` = `Data Source=cems.db` and
`Database:Provider` = `Sqlite`. Every other environment uses SQL Server (`Database:Provider` defaults to
`SqlServer`) and needs `ConnectionStrings__DefaultConnection` from protected configuration.

## Database and application

There are two migration sets with the same model:

- `ApplicationDbContext` → `CEMS/Migrations/` (SQLite, Development)
- `SqlServerApplicationDbContext` → `CEMS/Migrations/SqlServer/` (LocalDB tests, Azure SQL)

Pass `--context` to every `dotnet ef` command. A model change needs a migration in **both** sets.

From the solution root (this folder):

```cmd
dotnet tool restore
dotnet ef migrations list --project CEMS --context ApplicationDbContext
dotnet ef database update --project CEMS --context ApplicationDbContext
dotnet run --project CEMS
```

Before applying `EnforceCategoryNameUniqueness`, run the duplicate/length preflight queries in
`docs/Project1-Traceability.md`. Stop the app with Ctrl+C before rebuilding (a running `CEMS.exe`
locks the build output).

## Automated tests

```cmd
dotnet build CEMS.Tests
dotnet test CEMS.Tests --list-tests
dotnet test CEMS.Tests
```

The test fixture applies the SQL Server migration set to each disposable database.
CI (`.github/workflows/cems-ci.yml`) runs the same suite on a Windows runner with LocalDB.

## Roles, error handling, and quality checks

- Participant access follows account registration. Organizer access is granted by an Administrator
  under Administration → Organizer Access. A role change applies in the user's next sign-in.
- Organizers manage owned Events and view their participants. Organizer + Administrator accounts may
  view participants of any Event. Administrator-only accounts cannot.
- Administrators page through all Events (10/25/50), cancel eligible Published Events, and manage Categories.
- Every state-changing form uses POST with anti-forgery validation.
- In non-Development environments, unexpected faults reach `/Home/Error` (HTTP 500, generic message).

## Release and deployment (Azure App Service + Azure SQL)

Live deployment: https://cems-kelvin-ucvds.azurewebsites.net (Windows F1 + Azure SQL free offer).

```cmd
dotnet publish CEMS\CEMS.csproj -c Release -o artifacts\CEMS-Release
dotnet ef migrations script --idempotent --project CEMS --context SqlServerApplicationDbContext -o artifacts\cems-idempotent.sql
```

`artifacts/` is generated output and is ignored by Git. The full procedure (resources, SQL runtime user,
app settings, firewall, manual and GitHub Actions release) is in `docs/Operations-SOP.md`.

- `.github/workflows/cems-ci.yml`: build, real SQL Server tests, Release ZIP + SHA-256, migration script.
- `.github/workflows/cems-deploy-azure.yml`: on `main`, runs CI, then deploys the same ZIP with OIDC.
  It stays skipped until the `AZURE_WEBAPP_NAME` repository variable exists, and never migrates.
- `.github/workflows/cems-provision-azure.yml` + `infrastructure/main.bicep`: candidate IaC (validate/what-if first).
- `deploy/sql/`: runtime user and proposed Administrator bootstrap scripts.

Migrations are applied separately by the SQL administrator. Never use `EnsureCreated` or drop the database.
Open decisions (runtime support for .NET 8, Administrator bootstrap, time zone) are tracked in
`docs/Production-Readiness.md`; recovery steps are in `docs/Recovery-and-Incident-Response.md`.
