# CEMS Production Readiness

Engineering record for cloud deployment, DevOps, IaC and operational controls. These items have
no SRS identifiers; SRS acceptance (AC-008, AC-010, AC-012, AC-013) stays in `Project1-Traceability.md`.

Statuses follow the traceability legend.

## Deployed environment (observed 2026-12-11)

| Item | Value |
| --- | --- |
| Live URL | https://cems-kelvin-ucvds.azurewebsites.net |
| Subscription | Azure for Students (ID kept private) |
| Resource group | `rg-cems-kelvin` (East US 2) |
| App Service plan | `cems-kelvin-ucvds-plan`, Windows, Free F1, East US 2 |
| Web App | `cems-kelvin-ucvds`, HTTPS Only = true, FTPS disabled, TLS 1.2, 32-bit worker |
| SQL logical server | `cemsdb-kelvin-ucvds.database.windows.net`, Central US |
| Database | `cemsdb`, `GP_S_Gen5_2` serverless, free offer = true, exhaustion = AutoPause |
| Schema head | `20261205195249_InitialSqlServer` (10 tables) |
| Source commit | `8243970` |
| Release ZIP | self-contained `win-x86` publish, SHA-256 `8FE0F11F9FB2FE3DF794B624CD48F3881731C6B20BEF5FE149FF18EF1529646A` |
| App settings (names only) | `ASPNETCORE_ENVIRONMENT=Production`, `Database__Provider`, `ConnectionStrings__DefaultConnection` (runtime user), `WEBSITE_TIME_ZONE=SA Western Standard Time` |
| SQL firewall | 32 IP-specific rules (Web App possible outbound IPv4s); temporary client rule removed; "Allow Azure services" not enabled |
| Deployment path executed | Manual, via Azure CLI (`az webapp deploy`) |

Deviations from the planned procedure, all recorded:

- **Runtime:** App Service Windows no longer lists .NET 8 (only `dotnet:10`, `dotnet:11`). The app was published
  self-contained for `win-x86`, so it carries its own .NET 8 runtime; the target framework was not changed.
  The instructor accepted any working deployment regardless of runtime support.
- **SQL region:** East US 2 returned `RegionDoesNotAllowProvisioning` for new SQL servers, and the first
  server name stayed reserved there, so the server was created as `cemsdb-kelvin-ucvds` in Central US.
- **Plan OS:** the current Azure CLI creates Linux plans by default. An empty Linux F1 plan from a first attempt
  was deleted and recreated with `--is-linux false`.
- **Subscription providers:** `Microsoft.Sql` and `Microsoft.Web` had to be registered on the new subscription.
- **Time zone:** App Service runs in UTC, so events entered in Puerto Rico local time appeared already started.
  `WEBSITE_TIME_ZONE=SA Western Standard Time` (UTC−4, no DST) was set so `TimeProvider.GetLocalNow()` matches
  the times users enter.
- **Administrator bootstrap:** `admin@cems-demo.test` registered on the site, then `deploy/sql/bootstrap-administrator.sql`
  was run as SQL administrator. Verified: Administrator role has exactly 1 member.

## Repository changes made for deployment (2026-12-05)

| Change | Reason |
| --- | --- |
| `Program.cs`: provider chosen by `Database:Provider` (`Sqlite` in Development, `SqlServer` elsewhere) | The app was hard-wired to SQLite and could not use Azure SQL |
| `SqlServerApplicationDbContext` + `Migrations/SqlServer/20261205195249_InitialSqlServer` | The original migrations are SQLite-typed (`TEXT` keys, SQLite autoincrement) and cannot build a SQL Server schema |
| Design-time factories for both contexts | `dotnet ef` needs `--context ApplicationDbContext` (SQLite) or `--context SqlServerApplicationDbContext` |
| Test fixture migrates with `SqlServerApplicationDbContext` | Previously it applied SQLite migrations to LocalDB, which would fail |
| `appsettings.json` no longer has a connection string; Development file has SQLite path + provider | Production must fail closed if the App Service setting is missing |
| `.github/workflows/cems-ci.yml`, `cems-deploy-azure.yml`, `cems-provision-azure.yml` | CI gate, gated OIDC deploy, candidate IaC workflow |
| `infrastructure/main.bicep` | Candidate F1 + free SQL template |
| `deploy/sql/create-runtime-user.sql`, `deploy/sql/bootstrap-administrator.sql` | Runtime least privilege; proposed Administrator bootstrap |

The application's Event, Registration, Category, authorization and paging rules were not changed.

## Decisions and blockers

| Item | Status | Notes |
| --- | --- | --- |
| Runtime | VERIFIED FOR SCOPE | Self-contained `win-x86` .NET 8 publish runs on Windows F1 (HTTP 200 on `/Events`, Details, Login). .NET 8 is out of support (2026-11-10, [Azure update](https://azure.microsoft.com/en-us/updates/558033/)); accepted by the instructor for this delivery. |
| Production Administrator bootstrap | VERIFIED FOR SCOPE | Self-registration + `bootstrap-administrator.sql` as SQL admin; Administrator then granted Organizer from the site. |
| Time zone / DST | VERIFIED FOR SCOPE | `WEBSITE_TIME_ZONE=SA Western Standard Time` (Puerto Rico, no DST). Events dated in the future are listed and publishable. |
| CI LocalDB on `windows-2025` | IMPLEMENTED—UNVERIFIED | The step fails loudly if LocalDB is missing; it never skips tests. |
| SQL Server test suite | IMPLEMENTED—UNVERIFIED | Not run locally (no LocalDB on this machine). First real run will be CI. |
| Bicep template | IMPLEMENTED—UNVERIFIED | Not validated; `az bicep build`/`validate`/`what-if` NOT EXECUTED. |
| Deploy workflow | IMPLEMENTED—UNVERIFIED | Inert until `AZURE_WEBAPP_NAME` variable exists. |
| Automated migration job | DEFERRED | Migrations remain a manual, reviewed SQL-admin step (Operations-SOP §2). |
| AI agent (Codex) path | NOT EXECUTED | Not attempted. |
| Data Protection keys | IMPLEMENTED—UNVERIFIED | App Service persists keys under `%HOME%`; check sign-in survives a restart. |

## Deployment paths executed

| Path | Provisions | Migrates | Deploys | Status |
| --- | --- | --- | --- | --- |
| Manual | Student (Azure CLI) | Student (SQL admin, `dotnet ef database update`) | Student (`az webapp deploy`) | VERIFIED FOR SCOPE (2026-12-11) |
| Hybrid | Student (portal) | Student (SQL admin) | GitHub Actions (OIDC) | NOT EXECUTED |
| Automated | `cems-provision-azure.yml` (Bicep) | Manual (deferred) | GitHub Actions | PARTIAL (artifacts only) |
| AI agent-assisted | Agent-authored PR, pipeline executes | — | — | NOT EXECUTED |

## Deployed acceptance checklist (fill in on the live URL)

| Scenario | Expected | Observed |
| --- | --- | --- |
| Public catalog and Details over HTTPS | Eligible Events; filters and 10/25/50 paging retained | 2026-12-11: catalog lists the 2 Published future Events; Draft and Cancelled hidden; Details/2 HTTP 200. Filter/paging interaction not separately recorded. |
| Participant register, Registration, My Registrations, refresh | Capacity and persistence correct | 2026-12-11: `student@cems-demo.test` registered for "pizza"; Details shows 1 current, 24 remaining of 25; row present in Azure SQL. |
| Organizer management; foreign roster refused | Owner-scoped; foreign access refused | Organizer created, edited and published Events. Foreign-roster refusal: NOT EXECUTED (only one Organizer exists). |
| Administrator + dual-role contracts | Admin-only denied roster; dual-role allowed | Administrator created Categories and granted Organizer. Event "demo 1" is Cancelled (acting role not recorded). Dual-role check: NOT EXECUTED. |
| Rejected mutation | No partial/unauthorized write | 2026-12-11: second Registration attempt shows "You already have a current Registration for this Event"; database has no duplicate (UserId, EventId) rows. |
| Redeploy/restart | Records remain; sign-in policy observed | Partial: the app restarted after the `WEBSITE_TIME_ZONE` change and all accounts, Events and the Registration remained. ZIP redeploy: NOT EXECUTED. |
| Runtime SQL authority | DML works; `CREATE TABLE` as `cems_runtime` denied | 2026-12-11: `cems_runtime` reads Events (3 rows); `CREATE TABLE` → "permission denied in database 'cemsdb'". Roles: `db_datareader`, `db_datawriter`. |
| Recovery rehearsal | Restore into new DB or documented blocker | NOT EXECUTED |

## Evidence to record

Commit SHA, CI run URL, test counts, ZIP SHA-256, deploy run URL, live URL, `__EFMigrationsHistory`
head, resource inventory, budget, and dates.
