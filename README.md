# Campus Events Management System (CEMS)

CEMS is a server-rendered ASP.NET Core MVC/Razor application with Identity, EF Core,
project-owned CSS, and an xUnit test project.

## Repository layout

- `CEMS/`: MVC application (`CEMS.csproj`, `net8.0`, namespace `CEMS`)
- `CEMS.Tests/`: relational and authenticated HTTP tests (SQL Server fixture)
- `docs/Project1-Traceability.md`: requirements and acceptance record (Lessons 8–9 and final view)
- `docs/traceability.md`, `docs/lesson-03-traceability.md`: earlier lesson records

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

`ConnectionStrings:DefaultConnection` defaults to `Data Source=cems.db` in `appsettings.json`.

## Database and application

From the solution root (this folder):

```cmd
dotnet tool restore
dotnet ef migrations list --project CEMS
dotnet ef database update --project CEMS -- --environment Development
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

Known gap: the migrations were generated for SQLite. Applying them to SQL Server may fail on `TEXT`
key columns, which blocks the SQL Server suite until provider-specific migrations exist.

## Roles, error handling, and quality checks

- Participant access follows account registration. Organizer access is granted by an Administrator
  under Administration → Organizer Access. A role change applies in the user's next sign-in.
- Organizers manage owned Events and view their participants. Organizer + Administrator accounts may
  view participants of any Event. Administrator-only accounts cannot.
- Administrators page through all Events (10/25/50), cancel eligible Published Events, and manage Categories.
- Every state-changing form uses POST with anti-forgery validation.
- In non-Development environments, unexpected faults reach `/Home/Error` (HTTP 500, generic message).

## Release and deployment

```cmd
dotnet publish CEMS\CEMS.csproj -c Release -o artifacts\CEMS-Release
```

`artifacts/` is generated output and is ignored by Git. On the instructor-approved host, supply
`ConnectionStrings__DefaultConnection` and `ASPNETCORE_ENVIRONMENT=Production` through protected
configuration. Confirm the database identity and backup, then apply migrations using the approved
procedure. Never use `EnsureCreated` or drop the database. Record the URL, schema version, and smoke
results in `docs/Project1-Traceability.md`.

Pending decisions: the host, SQL Server target, and the application time zone/DST policy.
