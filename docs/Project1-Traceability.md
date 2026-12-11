# Project 1 — CEMS traceability and acceptance evidence

Prior records (Phases 1–7) remain in `docs/traceability.md` and `docs/phase-03-traceability.md`
with their original dates and environments. This file carries Phases 8–9 and the final acceptance view.

## Requirement status legend

- PLANNED: requirement-related implementation is scheduled.
- DEFERRED: requirement-related work has an explicit approved deferral.
- PARTIAL: only part of the required scope is complete or supported by observed results.
- IMPLEMENTED—UNVERIFIED: implementation exists; the relevant observed check is outstanding.
- VERIFIED FOR SCOPE: a bounded behavior has been observed successfully.
- FAILED: an executed check did not meet its expected result.
- BLOCKED—POLICY UNDECIDED: work cannot proceed until an instructor/institution decision is supplied.

Use NOT EXECUTED only in the verification/evidence field for an activity that has not run.

## Known environment facts (2026-11-10)

- Repository layout differs from the course text: `CEMS/` (app, namespace `CEMS`) and `CEMS.Tests/`;
  there is no `CampusEvents.slnx`. The workspace is **not a Git repository** yet.
- Development database: SQLite (`CEMS/cems.db`, `Program.cs` → `UseSqlite`).
- Test fixture: SQL Server LocalDB (`IsolatedSqlServerDatabase`), **not installed** on this machine
  per the Phase 6 record; `CEMS_TEST_SQLSERVER` not set.
- Existing migrations were generated for SQLite (`TEXT` key columns). Applying them to SQL Server is
  expected to fail on `TEXT` primary/index key columns (e.g. `AspNetUsers.Id`). This is a pre-existing
  risk that blocks the SQL Server suite and any SQL Server deployment until provider-specific migrations
  are produced. Recorded as a gap, not silently fixed in this phase.
- Phase 8/9 code was authored while the IDE terminal returned no output, so **build and tests were not
  executed by the author**. Every new row is therefore IMPLEMENTED—UNVERIFIED until you run them.

## Phase 8 records

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| `UC-006`, `FR-REG-009`, `FR-REG-010` | `EventsController.Registrations`, `OrganizerRegistrationViewModel`, `Views/Events/Registrations.cshtml`, Manage link | `OrganizerOversight_OwnerForeignAndDualRoleScopesAreEnforced`, `RegistrationLinks_ReflectIndependentRolesAndOwnerScope`: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | Organizer required; Administrator only widens resource scope (dual-role exception). |
| `FR-ADM-001`, `BR-AUT-003`, `BR-AUT-004` | Class-level `[Authorize(Roles = Administrator)]` on `AdminController`, `AdminUsersController`, `AdminCategoriesController` | `AdminRoutes_RequireAdministrator` (4 cases, anonymous + Participant): NOT EXECUTED | IMPLEMENTED—UNVERIFIED | |
| `FR-ADM-002`, `UC-007` | `AdminUsersController.GrantOrganizer/RemoveOrganizer` | `OrganizerRole_GrantAndRemoveChangeMembershipOnly`: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | Only Organizer membership changes; fresh sign-in required. Self-grant not forbidden (see Phase 9 analysis). |
| `FR-ADM-003`, `UC-008` | `AdminController.Events`, `AdminEventsViewModel`, `Views/Admin/Events.cshtml` | `AdminEvents_EmptyAndFirstPageBoundaries_AreExplicit` (4), `AdminEvents_PaginatesAcrossAllOwnersAndStatuses_WithStablePageState`: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | All owners/statuses, 10/25/50, 400 on invalid size, normalized page. |
| `FR-ADM-004`, `FR-EVT-010`, `UC-008` | `AdminController.CancelEvent` (locked, `TimeProvider`) | `AdminCancel_FuturePublishedOtherOwnersEvent_RetainsOrganizerId`, `AdminCancel_MissingAntiforgeryTokenIsRejected`, `AdminCancel_RejectsInvalidStateAndTime` (4): NOT EXECUTED | IMPLEMENTED—UNVERIFIED | Exact-start refused; `OrganizerId` retained. |
| `FR-ADM-005`, `FR-ADM-006`, `BR-CAT-001` | `CategoryInputModel`, `AdminCategoriesController` Create/Edit, collation + `IX_Categories_Name`, migration `20261110190000_EnforceCategoryNameUniqueness` | `Categories_CaseVariantNamesConflict`, `CategoryDatabase_UniqueIndexRejectsCaseVariants`: NOT EXECUTED; migration NOT APPLIED | IMPLEMENTED—UNVERIFIED | Hand-authored migration, provider branches: SQL Server `nvarchar(100) SQL_Latin1_General_CP1_CI_AS`; SQLite `COLLATE NOCASE` (ASCII-only case folding). |
| `FR-ADM-007`, `BR-CAT-002` | Delete GET (read-only), guarded `DeleteConfirmed`, inherited Restrict FK `FK_Events_Categories_CategoryId` | `CategoryDelete_ReferencedRefusedAndUnusedSucceeds`: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | FK name verified against `InitialCemsCatalog`. |
| `FR-ACC-006`, `AC-006`, `AC-007` | Inherited protections retained; Admin operations added | Cross-role matrix: NOT EXECUTED | PARTIAL | |

### Category migration preflight (run before `dotnet ef database update`)

SQLite (Development):

```sql
SELECT TRIM(Name) COLLATE NOCASE AS CandidateName, COUNT(*) AS MatchingRows
FROM Categories GROUP BY TRIM(Name) COLLATE NOCASE HAVING COUNT(*) > 1;
SELECT Id, Name, LENGTH(Name) FROM Categories WHERE LENGTH(Name) > 100;
```

SQL Server: use the two queries from Phase 8 (`LTRIM(RTRIM(...)) COLLATE SQL_Latin1_General_CP1_CI_AS`,
`DATALENGTH([Name]) / 2 > 100`). Both must return no rows.

## Phase 9 records

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| `NFR-SEC-005`, SRS §11, `AC-009` | `HomeController.Error` (explicit 500, no-store), `Views/Shared/Error.cshtml`, inherited `UseExceptionHandler("/Home/Error")` | `ErrorRoute_NonDevelopment_ReturnsGeneric500`: NOT EXECUTED; temporary-fault Production run: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | |
| `NFR-REL-002`, `BR-EVT-002`, `BR-EVT-006`, `FR-ADM-004` | `Services/EventWriteLock.cs` used by Publish, Organizer Cancel, Admin CancelEvent, Edit, DeleteConfirmed, `RegistrationService`, Registration Cancel | `EditAndPublish_OrderedWritesUseAuthoritativeState` (2), `EditAndRegistrationCancel_OrderedWritesUseAuthoritativeState` (2): NOT EXECUTED | IMPLEMENTED—UNVERIFIED | Deviation: kept the provider-neutral no-op `UPDATE` lock instead of `UPDLOCK, HOLDLOCK` (SQL Server-only, breaks SQLite). Ordered schedules only; forced lock-blocking interleavings: NOT EXECUTED. |
| `FR-REG-007`, `BR-REG-*` | `RegistrationsController.Cancel`: lock Event, recheck owned Registration and start | Inherited `OwnCancellation_DoesNotDeleteAnotherUsersRegistration` + new ordered cases: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | |
| `NFR-USA-001` | `_Layout.cshtml`: Register/Login shown only to anonymous users; Administration link for Administrators | Browser check: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | Bounded fix: authenticated Participants previously saw Login/Register. |
| Time-zone / DST policy | `TimeProvider.GetLocalNow()` (host-local wall clock) | — | BLOCKED—POLICY UNDECIDED | Needs instructor-approved zone ID and DST rule before deployment. |
| `NFR-SEC-001` | Role + owner guards on all protected endpoints | Direct HTTP tests above: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | |
| `NFR-SEC-002` | ASP.NET Core Identity password hashing | Config review only | IMPLEMENTED—UNVERIFIED | |
| `NFR-SEC-003` | `[ValidateAntiForgeryToken]` on every POST (Account, Events, Registrations, Admin*, Categories) | Missing-token tests: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | |
| `NFR-SEC-004` | Seed credentials from user secrets; `appsettings.json` holds only the SQLite path | Repository secret review: NOT EXECUTED | PARTIAL | |
| `NFR-PER-001` | Public browse/Details | Timed measurement (500 Events / 2,000 Registrations): NOT EXECUTED | PARTIAL | |
| `NFR-PER-002` | Count/filter/order/Skip/Take before materialization (public + Admin) | Code review done 2026-11-10; SQL observation NOT EXECUTED | IMPLEMENTED—UNVERIFIED | |
| `NFR-USA-*`, `NFR-ACC-*`, `NFR-COM-*` | Razor labels, headings, role=status/alert, focus styles | Two browsers + viewport + keyboard: NOT EXECUTED | PARTIAL | |
| `AC-010` | `CEMS.Tests/` cumulative suite | `dotnet test --list-tests` and full run: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | Blocked by LocalDB absence and SQLite-typed migrations on SQL Server. |
| `AC-011` | Combined NFR checks | NOT EXECUTED | PARTIAL | |
| `AC-012` | `dotnet publish -c Release`; approved host | Host, URL, migration, smoke: NOT EXECUTED | PARTIAL | Host not yet supplied by instructor. |
| `AC-013` | Root `README.md` | README command review: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | |

### Independent-authority limitation (documented, not implemented)

An Administrator-only account is denied `/Events/Registrations/{id}`, but `AdminUsersController.GrantOrganizer`
does not forbid self-grant. After granting itself Organizer and signing in again, that account holds both
roles and can read foreign participant names/emails under the UC-006 dual-role exception. This is
authorized behavior after acquiring a permission, not an endpoint bypass. Separation of duties would need
its own approved requirements (restricted role assignment, independent approval, audit), so it is out of
scope for this slice.

## Evidence context

Date: 2026-11-10 | Environment / dataset: Windows, .NET SDK 8.0.427 (from `build.log`), SQLite Development DB, no LocalDB |
Procedure / command or scenario: Source authoring and static review only | Observed outcome: Not executed |
Commit / repository reference: none (not a Git repository)

### Observed 2026-11-10 (student terminal, Development, SQLite `CEMS/cems.db`)

- First `dotnet ef database update` FAILED: `NotSupportedException` — SQLite does not support
  `AlterColumnOperation` (hand-written migration had no target model). No SQL was executed.
- Corrected the SQLite branch to `CREATE UNIQUE INDEX "IX_Categories_Name" ON "Categories" ("Name" COLLATE NOCASE)`.
- Second `dotnet ef database update`: build succeeded; migration `20261110190000_EnforceCategoryNameUniqueness`
  applied; history row inserted; `Done.` (implies the preflight had no case-insensitive duplicates).
- `dotnet run --project CEMS`: build succeeded (CEMS project compiles with Phase 8/9 code); Identity seed ran;
  listening on `http://localhost:5281`, environment Development.
- Browser scenarios, `dotnet test`: NOT EXECUTED.

## Cloud deployment records (2026-12-05)

Earlier "not a Git repository" notes are superseded: the repository is
`github.com/KelvinRivera/Projecto-Full-Stack-`, branch `main`, base commit `4f6cab5`.
Engineering details and blockers are in `docs/Production-Readiness.md`.

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| `AC-010` | `CEMS.Tests/` with SQL Server migration set; `.github/workflows/cems-ci.yml` | Local Release build of app + tests: succeeded 2026-12-05 (0 warnings, 0 errors). Test run: NOT EXECUTED (no LocalDB locally; CI not yet run) | IMPLEMENTED—UNVERIFIED | Fixture previously applied SQLite migrations to SQL Server; corrected. |
| `AC-012` | Azure App Service F1 + Azure SQL free; `cems-deploy-azure.yml`; `infrastructure/main.bicep` | Resources, deploy, live smoke: NOT EXECUTED | PARTIAL | Runtime (.NET 8 EOL), Administrator bootstrap, time zone pending decisions. |
| `AC-013` | `README.md`, `docs/Operations-SOP.md`, `docs/Recovery-and-Incident-Response.md` | Document review only | IMPLEMENTED—UNVERIFIED | |
| `AC-008`, `NFR-REL-001` | Persisted Azure SQL; migrations outside the app | Redeploy/restart persistence: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | |
| `NFR-SEC-004` | No connection string in `appsettings.json`; App Service settings; least-privilege `cems_runtime` | Runtime-permission check: NOT EXECUTED | PARTIAL | |
| SQL Server schema | `Migrations/SqlServer/20261205195249_InitialSqlServer` | Idempotent script generated 2026-12-05 (`artifacts/cems-idempotent.sql`, SQL Server types, IDENTITY keys) | IMPLEMENTED—UNVERIFIED | Not applied to any SQL Server yet. |
| UC-001–UC-008 on deployed URL | — | Deployed acceptance checklist: NOT EXECUTED | PLANNED | |

## Deployed acceptance records (2026-12-11)

Environment: Azure App Service `cems-kelvin-ucvds` (Windows F1, East US 2) + Azure SQL `cemsdb` (free offer,
Central US). URL https://cems-kelvin-ucvds.azurewebsites.net. Commit `8243970`; ZIP SHA-256
`8FE0F11F9FB2FE3DF794B624CD48F3881731C6B20BEF5FE149FF18EF1529646A`; schema head `20261205195249_InitialSqlServer`.
Data: fictional accounts `admin@`, `organizer@`, `student@cems-demo.test`. Full detail in `docs/Production-Readiness.md`.
These rows supersede the earlier NOT EXECUTED values for the same references.

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| `AC-012` | Manual Azure CLI deployment | Live HTTPS: `/Events`, `/Events/Details/2`, `/Account/Login` HTTP 200; catalog shows Published future Events only | PARTIAL | Workflows demonstrated: Visitor, Participant, Organizer, Administrator. Not yet: foreign-roster refusal, dual-role, ZIP redeploy persistence. |
| `UC-001`, `FR-SRH-*` | Public catalog | 2 Published future Events listed; Draft/Cancelled hidden | VERIFIED FOR SCOPE | Search/filter/paging interaction not recorded separately. |
| `UC-002`–`UC-003`, `FR-REG-*` | Participant registration | `student@` registered for "pizza": 1 current, 24 of 25 remaining; persisted in Azure SQL | VERIFIED FOR SCOPE | |
| `AC-008`, `NFR-REL-003`, `BR-REG-*` | Duplicate refusal | Second attempt: "You already have a current Registration for this Event"; no duplicate rows | VERIFIED FOR SCOPE | |
| `UC-004`–`UC-005` | Organizer lifecycle | Organizer created, edited, published Events | VERIFIED FOR SCOPE | Foreign-owner refusal NOT EXECUTED. |
| `UC-007`, `FR-ADM-002`, `FR-ADM-005` | Administrator | Categories created; Organizer granted to `organizer@` | VERIFIED FOR SCOPE | |
| `FR-ADM-004` / `FR-EVT-009` | Cancellation | Event "demo 1" persisted as Cancelled | PARTIAL | Acting role (Organizer or Administrator) not recorded. |
| `NFR-REL-001` | Persistence across restart | App restarted after app-setting change; all rows remained | PARTIAL | ZIP redeploy NOT EXECUTED. |
| `NFR-SEC-004` | Secrets / least privilege | Connection string only in App Service settings; `cems_runtime` `CREATE TABLE` denied; temporary client firewall rule removed | VERIFIED FOR SCOPE | |
| `AC-010` | CI on GitHub Actions | Run result for `8243970` not inspected | IMPLEMENTED—UNVERIFIED | Check the Actions tab and record counts. |
