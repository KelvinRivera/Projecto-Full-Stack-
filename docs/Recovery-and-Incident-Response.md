# CEMS Recovery and Incident Response

## Principles

- Replacing the ZIP does not undo a migration. Check schema compatibility before rolling back the app.
- Never delete or reset data to make a release look healthy.
- Restore into a **new** database first; switch the app to it only after verification.

## Application rollback

1. Find the previous good release in the Operations-SOP release log (commit + ZIP SHA-256).
2. Re-run `CEMS Azure Deploy` on that commit (workflow_dispatch) or deploy its retained ZIP manually.
   CI artifacts are kept 14 days; keep a private copy of the ZIP for longer if needed.
3. Confirm the previous code works with the current schema head. Additive migrations are usually
   compatible; removed/renamed columns are not.
4. Smoke test `/Events`, sign-in, and one Registration.

## Database recovery

1. Azure SQL → database → Restore → point in time, into a new database name (e.g. `cemsdb-restore`).
   Free-offer limits may affect restore; record any blocker.
2. Verify row counts and `__EFMigrationsHistory` in the restored copy.
3. Create the `cems_runtime` user in the restored database.
4. Change `ConnectionStrings__DefaultConnection` to the restored database and restart.

## Common incidents

| Symptom | First checks |
| --- | --- |
| HTTP 500 after deploy | App Service log stream; `ConnectionStrings__DefaultConnection` name and value; firewall has current outbound IPs; schema applied |
| SQL login fails | `cems_runtime` exists in `cemsdb` (contained user), password, TLS settings |
| Database unavailable | Free allowance exhausted (AutoPause until next month); report, do not enable billing |
| Users signed out after restart | Data Protection keys location (`%HOME%\ASP.NET\DataProtection-Keys` on App Service) |
| OIDC login fails | Federated credential subject (repo, branch `main`, immutable-ID format), secrets, role scope |

## Rehearsal record

| Date | Scenario | Environment | Result |
| --- | --- | --- | --- |
| — | Point-in-time restore into new DB | Not executed | NOT EXECUTED |
| — | Redeploy previous ZIP | Not executed | NOT EXECUTED |
