# CEMS Traceability Evidence

## Lesson 1 — Working Traceability Evidence

**Environment:**
- SDK: .NET 8.x
- OS: Windows
- Browser: Pending (record during manual verification)

**Check date:** 2026-11-03

**Last commit ID:** Pending (record after first commit)

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| SRS §3.1-3.2 | `Program.cs`, MVC project, `wwwroot/css/site.css`, `CEMS.Tests`, Git repository | `dotnet build` succeeded (0 errors, 0 warnings); `dotnet test` passed (1/1) | **PARTIAL** | MVC architecture contributes to the broader design constraints; record remaining SRS work |
| SRS §9.2 | `GET /Events` → controller → Razor → HTML | Automated: `Index_ReturnsViewWithExpectedTemporaryTitle` passed; Manual: Pending browser Network observation | **IMPLEMENTED—UNVERIFIED** | Update to `VERIFIED FOR LESSON SLICE` when the relevant HTML response has been observed in browser |

**Evidence context:**
- Date: 2026-11-03
- Environment / dataset: .NET 8.x, Windows, no database in this slice
- Procedure / command: `dotnet build`, `dotnet test` (automated); browser scenarios pending
- Observed outcome: Build succeeded; test passed (1/1); manual checks pending
- Commit / repository reference: Pending (record an existing commit ID when available)

---

## Lesson 2 — Relational Data and the Public Event Catalog

**Environment:**
- SDK: .NET 8.x
- OS: Windows
- SQL Server: LocalDB not installed — database update and tests pending LocalDB installation
- Browser: Pending (record during manual verification)

**Check date:** 2026-11-03

**Last commit ID:** Pending (record after first commit)

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| UC-001 | `EventsController.Index`, `Details`; Events Razor Views | Catalog and Details browser scenarios | **PARTIAL** | Public catalog and Details retrieval are implemented. Remaining acceptance behavior: search, Category filtering, pagination, and registration availability. |
| FR-SRH-001 / BR-EVT-005 | `EventsController.Index`; `Views/Events/Index.cshtml` | migrated SQL Server catalog test output and public-list browser observation. | **IMPLEMENTED—UNVERIFIED** | The public catalog query uses the Published/upcoming predicate. |
| FR-SRH-002 | `EventsController.Index` | ordering assertion output and visible order. | **IMPLEMENTED—UNVERIFIED** | chronological order and ID tie-breaker are implemented. |
| FR-SRH-003 | `EventsController.Details`; `Views/Events/Details.cshtml` | Required manual Published Details browser scenario; authored automated Draft/missing-ID 404 test. | **IMPLEMENTED—UNVERIFIED** | Details and controlled missing-resource response are implemented. |
| FR-SRH-004 | `Views/Events/Details.cshtml` | Displayed Event fields and configured capacity | **PARTIAL** | Current availability requires the active-registration count. |
| FR-SRH-008 | Published-only `Details` query | Direct-link Cancelled Event scenario | **DEFERRED** | Remaining acceptance behavior: direct Details access to previously Published Cancelled Events. |
| BR-EVT-001 / BR-EVT-003 / BR-EVT-004 | `ApplicationDbContext`; `InitialCemsCatalog` migration | Required applied-schema check-constraint and FK inspection; optional invalid-write integration test. | **IMPLEMENTED—UNVERIFIED** | Date, capacity, and Category constraints are mapped in the initial migration. |
| BR-CAT-001 | Category relational mapping | Category-name uniqueness scenario | **DEFERRED** | Remaining acceptance behavior: case-insensitive Category-name uniqueness. |
| BR-CAT-002 | Event–Category restricted-delete mapping | Required migration FK inspection; optional rejected-delete test. | **IMPLEMENTED—UNVERIFIED** | Restricted Category deletion is configured. |
| NFR-SEC-004–005 / NFR-ACC-002–003 / NFR-COM-002 | Configuration and 404 handling; `Views/Events`; `wwwroot/css/site.css` | safe-config review, keyboard/focus inspection, error-page observation, and viewport checks. | **PARTIAL** | Security, accessibility, and responsive behavior require environment-specific observations. |
| NFR-PER-001–002 | Composed public query in `EventsController.Index` | generated SQL and executed database-command logs. | **PARTIAL** | eligibility is evaluated in SQL, but result count remains unbounded in this lesson. |
| AC-001 / AC-005 / AC-008–011 / AC-013 | Relational models, queries, migrations, tests, and setup workflow | actual migration/restart observations, test output, browser checks, and setup/repository references. | **PARTIAL** | Record requirements individually as their related workflows and checks are completed. |

**Evidence context:**
- Date: 2026-11-03
- Environment / dataset: .NET 8.x, Windows, SQL Server LocalDB not installed
- Procedure / command: `dotnet build` succeeded (0 errors, 0 warnings for both CEMS and CEMS.Tests); `dotnet test` NOT EXECUTED — LocalDB unavailable
- Observed outcome: Build succeeded for both projects; migration files generated; database update and automated tests pending LocalDB installation
- Commit / repository reference: Pending (record after commit)

---

## Lesson 6 — Event Lifecycle, Business Rules, and Protected Mutations

**Environment:**
- SDK: .NET 8.x
- OS: Windows
- App database (Development): SQLite (`CEMS/cems.db`, `Program.cs` uses `UseSqlite`)
- Test database: SQL Server LocalDB **not installed** (`SqlLocalDB.exe` not found; no `MSSQL*` service; `CEMS_TEST_SQLSERVER` not set)
- Browser: Pending (record during manual verification)

**Check date:** 2026-11-10

**Last commit ID:** Not available (workspace is not a Git repository)

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| `UC-005`, `FR-EVT-007`, `BR-EVT-002` | `EventsController.Publish`; Manage POST form; injected `TimeProvider` | Authored: `Publish_OwnedFutureDraft_UpdatesStateAndPublicDiscovery`, `Publish_RejectedStatesOrTimes_NeverWrite` (4 cases), `Lifecycle_ForeignOwnerCannotMutate` (Publish). Not executed: LocalDB unavailable | **IMPLEMENTED—UNVERIFIED** | Strict `StartDateTime <= now` refusal; owner-scoped query |
| `FR-EVT-008`, `BR-EVT-005`, `FR-SRH-001–002`, `FR-SRH-009` | Inherited `Index(search, categoryId, page, pageSize)` unchanged | Smoke: `GET /Events` → 200 on Development host. Search/page-size before/after Publish/Cancel authored in automated test; not executed | **IMPLEMENTED—UNVERIFIED** | Published/upcoming predicate and 10/25/50 contract preserved |
| `FR-EVT-009`, `BR-EVT-006` | `EventsController.Cancel`; Manage POST form | Authored: `Cancel_RefusesIneligibleStateOrStart` (4 cases), `Lifecycle_ForeignOwnerCannotMutate` (Cancel). Not executed | **IMPLEMENTED—UNVERIFIED** | Exact-start refusal |
| `FR-EVT-010`, `FR-SRH-008`, `BR-EVT-007` | `Details` accepts Published or Cancelled; cancellation notice in `Details.cshtml` | Smoke: `GET /Events/Details/999999` → 404. Cancelled Details 200 authored in automated test; not executed | **IMPLEMENTED—UNVERIFIED** | Cancelled is terminal; Draft Details remains 404 |
| `FR-EVT-011`, `BR-EVT-008` | `Delete` GET (AsNoTracking) + `Delete.cshtml`; guarded `DeleteConfirmed` POST | Smoke: `GET /Events/DeleteConfirmed/1` → 405; anonymous `GET /Events/Delete/1` → redirect (auth required). Authored: `Delete_ConfirmationGetIsSafe_AndPostDeletesDraft`, `Delete_RefusesPublishedCancelledAndForeign` (3 cases) | **PARTIAL** | Zero-current-Registration check requires Lesson 7 Registration data |
| `FR-EVT-004`, `FR-EVT-006`, `BR-EVT-001`, `BR-EVT-003–004`, `BR-EVT-009–010` | Edit GET/POST for owned Draft/Published; Cancelled refusal; `EventInputModel` + Category validation | Authored: `Edit_Published_ValidAndInvalidChanges`, `Edit_CancelledIsRefused`, updated `Edit_ForeignOrIneligibleEvent_DoesNotMutate` (2 cases). Not executed | **PARTIAL** | Published Capacity floor requires current-Registration count |
| `FR-EVT-005`, `FR-ACC-006`, `BR-AUT-001–002`, `BR-AUT-004` | Owner-scoped Manage; per-action `[Authorize(Roles = Organizer)]` and `Id + OrganizerId` queries | Smoke: anonymous `GET /Events/Manage` → redirect. Authored: `LifecyclePosts_RequireRoleAndAntiforgery` (4 cases) | **PARTIAL** | Participant/Administrator endpoints remain in later lessons |
| `NFR-SEC-001`, `NFR-SEC-003` | Role/owner guards; `[ValidateAntiForgeryToken]` on every lifecycle POST | Authored missing-token (400), anonymous, Participant, forged-ID tests. Not executed | **IMPLEMENTED—UNVERIFIED** | Checks are server-side; independent of rendered controls |
| `NFR-USA-003–004`, `NFR-ACC-001–003` | `Delete.cshtml` confirmation; `role="status"` / `role="alert"` feedback; `site.css` lifecycle styles | Smoke: `/css/site.css` → 200, contains inherited `.site-header` and new `.confirmation-panel`. Keyboard/screen-reader checks pending | **IMPLEMENTED—UNVERIFIED** | Record focus order and announcements in browser |
| `NFR-REL-001–002`, `AC-003`, `AC-005`, `AC-009–010` | Guarded mutations; cumulative test suite | `dotnet build` CEMS and CEMS.Tests: succeeded, 0 warnings, 0 errors. `dotnet test`: NOT EXECUTED (no SQL Server) | **PARTIAL** | Registration/capacity coverage arrives in Lesson 7 |

**Evidence context:**
- Date: 2026-11-10
- Environment / dataset: .NET 8.x, Windows; Development host on `http://localhost:5199` with seeded SQLite data; no SQL Server/LocalDB
- Procedure / command: `dotnet build CEMS/CEMS.csproj`; `dotnet build CEMS.Tests/CEMS.Tests.csproj`; HTTP smoke requests against `dotnet run --no-build`
- Observed outcome: Both builds succeeded (0 warnings, 0 errors). Smoke: `/Events` 200; `/Events/Details/999999` 404; `GET /Events/DeleteConfirmed/1` 405; `/Events/Manage` and `/Events/Delete/1` redirect anonymous users; `site.css` served with inherited and new rules. Automated lifecycle tests authored but not executed
- Commit / repository reference: Not available (no Git repository in workspace)
