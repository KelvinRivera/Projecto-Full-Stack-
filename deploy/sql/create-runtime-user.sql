-- CEMS runtime identity (Azure SQL contained database user).
-- Run ONLY in the verified CEMS database (e.g. cemsdb), signed in as the SQL administrator,
-- AFTER the reviewed migration script has been applied.
-- Replace the placeholder with a privately generated password. Never commit the real value.

CREATE USER [cems_runtime] WITH PASSWORD = '<unique-strong-runtime-password>';

-- Read and write rows only. No db_owner, no DDL, no migration authority.
ALTER ROLE db_datareader ADD MEMBER [cems_runtime];
ALTER ROLE db_datawriter ADD MEMBER [cems_runtime];

-- Verification: expect exactly db_datareader and db_datawriter.
SELECT r.name AS role_name
FROM sys.database_role_members AS m
JOIN sys.database_principals AS r ON r.principal_id = m.role_principal_id
JOIN sys.database_principals AS u ON u.principal_id = m.member_principal_id
WHERE u.name = 'cems_runtime';
