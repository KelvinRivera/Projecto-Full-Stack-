# CEMS Production Readiness

Engineering record for cloud deployment, DevOps, IaC and operational controls. These items have
no SRS identifiers; SRS acceptance (AC-008, AC-010, AC-012, AC-013) stays in `Project1-Traceability.md`.

Statuses follow the traceability legend. Nothing below has run against Azure yet.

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
| Runtime | BLOCKED—POLICY UNDECIDED | Project targets `net8.0`. .NET 8 support ended 2026-11-10 ([Azure update](https://azure.microsoft.com/en-us/updates/558033/)); existing apps keep running but get no patches, and the portal may not offer .NET 8 for new apps. Per course guidance the target framework was not changed. Options: select .NET 8 if offered, or test a self-contained `win-x86` publish. Instructor decision needed. |
| Production Administrator bootstrap | BLOCKED—POLICY UNDECIDED | Development seeding never runs in Production, so no roles/Administrator exist. Proposed: user self-registers, operator runs `deploy/sql/bootstrap-administrator.sql` as SQL admin. Needs approval before UC-007/UC-008 tests. |
| Time zone / DST | BLOCKED—POLICY UNDECIDED | Inherited. App Service Windows defaults to UTC, so `GetLocalNow()` will evaluate eligibility in UTC unless `WEBSITE_TIME_ZONE` or an approved policy is set. |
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
| Manual | Student (portal) | Student (SQL admin) | Student (`az webapp deploy`) | NOT EXECUTED |
| Hybrid | Student (portal) | Student (SQL admin) | GitHub Actions (OIDC) | NOT EXECUTED |
| Automated | `cems-provision-azure.yml` (Bicep) | Manual (deferred) | GitHub Actions | PARTIAL (artifacts only) |
| AI agent-assisted | Agent-authored PR, pipeline executes | — | — | NOT EXECUTED |

## Deployed acceptance checklist (fill in on the live URL)

| Scenario | Expected | Observed |
| --- | --- | --- |
| Public catalog and Details over HTTPS | Eligible Events; filters and 10/25/50 paging retained | Pending |
| Participant register, Registration, My Registrations, refresh | Capacity and persistence correct | Pending |
| Organizer management; foreign roster refused | Owner-scoped; foreign access refused | Pending |
| Administrator + dual-role contracts | Admin-only denied roster; dual-role allowed | Pending |
| Rejected mutation | No partial/unauthorized write | Pending |
| Redeploy/restart | Records remain; sign-in policy observed | Pending |
| Runtime SQL authority | DML works; `CREATE TABLE` as `cems_runtime` denied | Pending |
| Recovery rehearsal | Restore into new DB or documented blocker | Pending |

## Evidence to record

Commit SHA, CI run URL, test counts, ZIP SHA-256, deploy run URL, live URL, `__EFMigrationsHistory`
head, resource inventory, budget, and dates.
