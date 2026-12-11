# CEMS — SRS Requirement Traceability Matrix (RTM)

Project 1, Campus Events Management System. Each row links an SRS reference to its implementation,
its automated evidence, and its observed result on the deployed site.

- **Repository:** https://github.com/KelvinRivera/Projecto-Full-Stack-
- **Deployed URL:** https://cems-kelvin-ucvds.azurewebsites.net (Azure App Service Windows F1 + Azure SQL free offer)
- **Automated suite:** `dotnet test` → **88 passed, 0 failed** (2026-12-11, SQL Server LocalDB 17.0, real migrations,
  one disposable GUID-named database per test). Test files: `CEMS.Tests/*.cs`.
- **Detailed dated records:** `docs/Project1-Traceability.md` (per-phase history), `docs/Production-Readiness.md` (cloud),
  `docs/Operations-SOP.md` (release procedure).

## Status legend

- **VERIFIED**: executed automated tests and/or observed deployed behavior meet the requirement.
- **PARTIAL**: implemented and partly evidenced; the missing evidence is named in Notes.
- **IMPLEMENTED—UNVERIFIED**: implemented; the observed check has not been run.

## Use cases

| SRS reference | Requirement | Implementation | Automated evidence (passed) | Deployed evidence (2026-12-11) | Status |
| --- | --- | --- | --- | --- | --- |
| `UC-001`, `FR-SRH-*`, `NFR-PER-002` | Visitor browses Published upcoming Events; search, Category filter, 10/25/50 paging; Details | `EventsController.Index/Details`, `EventSearchViewModel`, `Views/Events/Index.cshtml`, `Details.cshtml` | `Index_ReturnsPublishedUpcomingEventsInChronologicalOrder`, `Index_SearchAndCategory_ReturnsOnlyMatchingPublicEvents`, paging cases (10/25/50), `Index_HandlesMalformedQueryThroughHttp`, `Details_DraftOrMissing_ReturnsEventNotFoundWith404` | Catalog lists only Published future Events; Draft and Cancelled hidden; Details HTTP 200 | VERIFIED |
| `UC-002`, `FR-ACC-*` | Account registration, login, protected access, logout | `AccountController` (Identity), cookie auth, `[Authorize]` | `Register_RequiresAuthenticationAndAntiforgery`, `AdminRoutes_RequireAdministrator` (anonymous/Participant), `LifecyclePosts_RequireRoleAndAntiforgery` | 3 accounts registered and signed in on the live site; `/Account/Login` HTTP 200 | VERIFIED |
| `UC-003`, `FR-REG-001`–`006`, `BR-REG-*` | Participant registers for an eligible Event; availability changes | `RegistrationsController.Register`, `RegistrationService.TryRegisterAsync` (transaction + Event lock + recount) | `Register_ValidPost_PersistsAndConfirms`, `Register_SecondAttempt_IsControlledDuplicate`, `SameUser_CannotRegisterTwice`, `DraftEvent_IsUnavailable`, `CancelledEvent_IsUnavailable` | `student@` registered for "pizza": 1 current, 24 of 25 remaining; duplicate attempt refused, no duplicate rows | VERIFIED |
| `UC-004`, `FR-REG-007`–`008` | Participant lists own Registrations, cancels, capacity released | `RegistrationsController.Mine/Cancel` (locks Event, rechecks owner and start) | `Mine_ListsOnlyTheSignedInUsersRegistrations`, `OwnCancellation_DoesNotDeleteAnotherUsersRegistration`, `EditAndRegistrationCancel_OrderedWritesUseAuthoritativeState` (2) | My Registrations shows the Registration; live cancellation: to be recorded in the demo video | VERIFIED (automated) |
| `UC-005`, `FR-EVT-001`–`010`, `BR-EVT-*` | Organizer manages owned Events: create Draft, edit, publish, cancel, delete eligible Draft | `EventsController` Manage/Create/Edit/Publish/Cancel/Delete, `EventWriteLock` | `Create_ValidPost_ForcesAuthenticatedOwnerAndDraft`, `Create_InvalidInput_RedisplaysFormWithoutWrite`, `Edit_*`, `Publish_*`, `Cancel_RefusesIneligibleStateOrStart`, `Delete_*`, `Lifecycle_ForeignOwnerCannotMutate`, `Manage_RealRoleAndOwnerScoping_IsEnforced` | Organizer created, edited and published 3 Events | VERIFIED |
| `UC-006`, `FR-REG-009`–`010` | Organizer views Registrations, current count, remaining capacity (owner scope; dual-role exception) | `EventsController.Registrations`, `OrganizerRegistrationViewModel` | `OrganizerOversight_OwnerForeignAndDualRoleScopesAreEnforced`, `RegistrationLinks_ReflectIndependentRolesAndOwnerScope` | To be recorded in the demo video | VERIFIED (automated) |
| `UC-007`, `FR-ADM-002`, `FR-ADM-005`–`007`, `BR-CAT-*` | Administrator grants/removes Organizer; Category create/edit/delete (case-insensitive unique; referenced Category not deletable) | `AdminUsersController`, `AdminCategoriesController`, unique index `IX_Categories_Name` | `OrganizerRole_GrantAndRemoveChangeMembershipOnly`, `Categories_CaseVariantNamesConflict`, `CategoryDatabase_UniqueIndexRejectsCaseVariants`, `CategoryDelete_ReferencedRefusedAndUnusedSucceeds` | Administrator created 3 Categories and granted Organizer to `organizer@` | VERIFIED |
| `UC-008`, `FR-ADM-001`, `FR-ADM-003`–`004` | Administrator cross-owner Event list with paging; cancel eligible Published Event, owner retained | `AdminController.Events/CancelEvent`, `AdminEventsViewModel` | `AdminEvents_EmptyAndFirstPageBoundaries_AreExplicit` (4), `AdminEvents_PaginatesAcrossAllOwnersAndStatuses_WithStablePageState`, `AdminCancel_FuturePublishedOtherOwnersEvent_RetainsOrganizerId`, `AdminCancel_MissingAntiforgeryTokenIsRejected`, `AdminCancel_RejectsInvalidStateAndTime` (4) | Event "demo 1" persisted as Cancelled; paging and cross-owner list: to be recorded in the demo video | VERIFIED (automated) |

## Acceptance criteria

| SRS reference | Criterion | Evidence | Status |
| --- | --- | --- | --- |
| `AC-001`–`AC-007` | Actor workflows with approved business rules | Use-case rows above | VERIFIED |
| `AC-008`, `NFR-REL-003` | Registrations never exceed capacity | `CompetingRequests_ForLastSeat_OnlyOnePersists`, `RegisterAndCapacityEdit_CompetingPostsPreserveInvariant`, `RegisterAndCapacityEdit_OrderedWritesPreserveInvariant` (2), `PublishedCapacity_BelowCurrentCount_IsRejected` | VERIFIED |
| `AC-009`, `NFR-SEC-005` | Generic error page for unexpected faults | `ErrorRoute_NonDevelopment_ReturnsGeneric500`; `UseExceptionHandler("/Home/Error")`, `Views/Shared/Error.cshtml` | VERIFIED |
| `AC-010` | Executed automated tests cover critical behavior | 88/88 passed locally (2026-12-11); GitHub Actions `CEMS CI` runs the same suite on every PR and on `main` | VERIFIED |
| `AC-011` | Required security, usability, accessibility, reliability, compatibility qualities | Security and reliability rows below; browser/keyboard/viewport checks not formally recorded | PARTIAL |
| `AC-012` | Deployed to an approved environment; workflows demonstrated there | Live URL above, manual CLI release verified 2026-12-11 (`/Events` HTTP 200). GitHub Actions CD (`cems-deploy-azure.yml`) run: pending OIDC setup | PARTIAL |
| `AC-013` | Setup, configuration, database, run and test documentation | `README.md`, `docs/Operations-SOP.md` | VERIFIED |

## Non-functional requirements

| SRS reference | Requirement | Evidence | Status |
| --- | --- | --- | --- |
| `NFR-SEC-001` | Server-side authorization independent of navigation | Role + owner predicates; foreign/forged tests (`Lifecycle_ForeignOwnerCannotMutate`, `Edit_ForeignOrIneligibleEvent_DoesNotMutate`, `Delete_RefusesPublishedCancelledAndForeign`, `AdminRoutes_RequireAdministrator`) | VERIFIED |
| `NFR-SEC-002` | Password hashing / verification | ASP.NET Core Identity `PasswordHasher` | VERIFIED |
| `NFR-SEC-003` | Anti-forgery on state-changing POSTs | `[ValidateAntiForgeryToken]` on every POST; missing-token tests return 400 | VERIFIED |
| `NFR-SEC-004` | Secrets outside source control | No connection string in `appsettings.json`; seed accounts in user secrets; Azure connection string only in App Service settings; runtime SQL user cannot `CREATE TABLE` (observed) | VERIFIED |
| `NFR-REL-001` | Committed changes persist | Azure SQL rows survived an app restart; relational tests | VERIFIED |
| `NFR-REL-002` | Rejected writes do not partially apply | Transactions + `EventWriteLock`; `Publish_RejectedStatesOrTimes_NeverWrite`, `Create_InvalidInput_RedisplaysFormWithoutWrite`, ordered-write tests | VERIFIED |
| `NFR-PER-001` | Browse/Details ~2 s with 500 Events / 2,000 Registrations | Not measured at that dataset size | IMPLEMENTED—UNVERIFIED |
| `NFR-PER-002` | Filter/count/page in the database before materialization | `CountAsync` + `Skip/Take` on `IQueryable` (public and Admin lists); paging tests | VERIFIED |
| `NFR-USA-001`–`004` | Navigation, preserved input, destructive-action confirmation, feedback | Role-aware `_Layout`, Delete confirmation page, `role="status"`/`role="alert"` messages; invalid-input tests re-display the form | PARTIAL |
| `NFR-ACC-001`–`003` | Labels, keyboard operation, headings, pagination state | Tag-helper labels, semantic headings, native links/buttons | PARTIAL |
| `NFR-COM-001`–`002` | Two current desktop browsers; laptop/mobile widths | Responsive project CSS; formal two-browser record not kept | PARTIAL |

## Known limitations (documented, not defects)

- An Administrator can grant Organizer to its own account and, after signing in again, use the dual-role
  read exception. Separation of duties would need new approved requirements.
- The application targets .NET 8 (out of support since 2026-11-10). It is deployed self-contained because
  App Service Windows only lists .NET 10/11.
- The application time zone is set on the host (`WEBSITE_TIME_ZONE=SA Western Standard Time`); stored times are wall-clock values.
