# CEMS Operations SOP (Azure App Service + Azure SQL)

Standard operating procedure for releasing CEMS. Fill in the bracketed fields with real values
after each step. Never write passwords, connection strings, tokens, or participant data here.

## Authorities (keep them separate)

| Identity | Can do | Must not do |
| --- | --- | --- |
| Azure subscription owner (student) | Create/delete the resource group and its resources | Be used by the app or the pipeline |
| SQL logical server administrator | Apply reviewed migrations, create `cems_runtime`, run the Administrator bootstrap | Be stored in App Service or GitHub |
| `cems_runtime` contained user | Read/write rows (`db_datareader`, `db_datawriter`) | Change schema; hold `db_owner` |
| GitHub OIDC deployment identity | Deploy a ZIP to the one Web App (Website Contributor, app scope) | Touch SQL, other resources, or the subscription |
| CEMS Administrator role | Application administration (Organizer access, Categories, Event oversight) | Anything in Azure |

## Recorded environment

| Item | Value |
| --- | --- |
| Subscription | Azure for Students (ID kept private) |
| Region | [region] |
| Resource group | [rg-cems-alias] |
| Web App / URL | [app-name] / https://[app-name].azurewebsites.net |
| App Service plan | [app-name-plan], Windows Free F1 |
| SQL logical server | [server].database.windows.net |
| Database | cemsdb, General Purpose serverless, free offer, AutoPause on exhaustion |
| Runtime stack | .NET 8 (project targets `net8.0`; see Production-Readiness runtime note) |
| Budget alerts | [$5 / $10] |

## 1. Pre-release checks

1. `git status --short` is clean; record the commit SHA.
2. CI (`CEMS CI`) passed for that commit. Record run URL, test counts, ZIP SHA-256.
3. Confirm the subscription: `az account show --output table`.

## 2. Schema (only when migrations changed, always before the app release)

1. Download `cems-migration-<sha>` from the CI run, or generate locally:
   ```cmd
   dotnet tool restore
   dotnet ef migrations script --idempotent --project CEMS --context SqlServerApplicationDbContext -o artifacts\cems-idempotent.sql
   ```
2. Review the SQL (tables, Identity tables, indexes, FKs, `__EFMigrationsHistory`).
3. Confirm the target is `cemsdb` on the recorded server, and that a restore point exists
   (Azure SQL automatic backups; record the latest restore time).
4. SQL server → Networking: add a rule for **your current client IPv4 only**.
5. Run the script in Query editor or an authorized client **as the SQL administrator**.
6. Verify: `SELECT MigrationId FROM __EFMigrationsHistory ORDER BY MigrationId;`
7. Remove the temporary client IP rule.

Never run migrations from the web app or from the deploy workflow. Never use `EnsureCreated`,
`EnsureDeleted`, or a drop/recreate.

## 3. First-time database setup (once)

1. Apply the schema (section 2).
2. Run `deploy/sql/create-runtime-user.sql` with a privately generated password.
3. Configure App Service app settings (section 4).
4. After the app is live, bootstrap the Administrator with `deploy/sql/bootstrap-administrator.sql`
   (pending instructor approval; see Production-Readiness).

## 4. App Service configuration

Web App → Settings → Environment variables → App settings:

| Name | Value |
| --- | --- |
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `Database__Provider` | `SqlServer` (also the default outside Development) |
| `ConnectionStrings__DefaultConnection` | `Server=tcp:[server].database.windows.net,1433;Initial Catalog=cemsdb;User ID=cems_runtime;Password=<private>;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;` |

Also: HTTPS Only = On, Minimum TLS 1.2, FTP disabled. Then add every Web App **outbound IPv4**
(Properties → Outbound IP addresses) as SQL firewall rules. Do not enable "Allow Azure services".

## 5. Release

### Manual path

```cmd
dotnet publish CEMS\CEMS.csproj -c Release -o artifacts\CEMS-Release
tar -a -cf artifacts\cems-release.zip -C artifacts\CEMS-Release .
certutil -hashfile artifacts\cems-release.zip SHA256
az login
az account set --subscription "Azure for Students"
az webapp deploy --resource-group [rg] --name [app-name] --src-path artifacts\cems-release.zip --type zip
```

Disable the GitHub deploy trigger (or leave `AZURE_WEBAPP_NAME` unset) during a manual release.

### Hybrid path (GitHub Actions)

1. Deployment Center → Source GitHub, branch `main`, GitHub Actions, **User-assigned identity (OIDC)**.
2. Delete the workflow Azure generates; keep only `cems-ci.yml` and `cems-deploy-azure.yml`.
3. Verify secrets `AZURE_CLIENT_ID`, `AZURE_TENANT_ID`, `AZURE_SUBSCRIPTION_ID` and create the variable
   `AZURE_WEBAPP_NAME`. The deploy job is skipped until that variable exists.
4. Merge to `main`; `CEMS Azure Deploy` runs CI, verifies the ZIP digest, deploys, and smoke-tests `/Events`.

## 6. Post-release verification

Run the checklist in `docs/Production-Readiness.md` (deployed acceptance) and record results in
`docs/Project1-Traceability.md`.

## 7. Release log

| Date | Commit | Path | CI run | ZIP SHA-256 | Schema head | Result |
| --- | --- | --- | --- | --- | --- | --- |
| [pending] | | | | | `20261205195249_InitialSqlServer` | |

## 8. Cleanup after grading

Only after grading and evidence retention are confirmed: delete the single resource group
(irreversibly deletes the database), check for other billed resources, and remove the OIDC
federated credential and its role assignment.
