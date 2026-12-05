-- CEMS production Administrator bootstrap (PROPOSED; requires instructor approval before use).
--
-- Why: the Development seeder (IdentitySeedData) never runs outside Development, so a new Azure SQL
-- database has no Administrator/Organizer roles and no Administrator account.
--
-- Procedure:
--   1. The future Administrator registers normally on the deployed site (/Account/Register) with a
--      password only they know. No credential is placed in configuration or in this script.
--   2. An operator signed in as the SQL administrator runs this script in the verified CEMS database,
--      with @Email set to that account's email.
--   3. The user signs out and signs in again so the cookie picks up the new role.
-- The script is idempotent and only adds roles / one role membership. It never creates passwords.

DECLARE @Email nvarchar(256) = N'<administrator-email>';

BEGIN TRANSACTION;

IF NOT EXISTS (SELECT 1 FROM AspNetRoles WHERE NormalizedName = N'ADMINISTRATOR')
    INSERT INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
    VALUES (CONVERT(nvarchar(450), NEWID()), N'Administrator', N'ADMINISTRATOR', CONVERT(nvarchar(max), NEWID()));

IF NOT EXISTS (SELECT 1 FROM AspNetRoles WHERE NormalizedName = N'ORGANIZER')
    INSERT INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
    VALUES (CONVERT(nvarchar(450), NEWID()), N'Organizer', N'ORGANIZER', CONVERT(nvarchar(max), NEWID()));

DECLARE @UserId nvarchar(450) = (SELECT Id FROM AspNetUsers WHERE NormalizedEmail = UPPER(@Email));
DECLARE @RoleId nvarchar(450) = (SELECT Id FROM AspNetRoles WHERE NormalizedName = N'ADMINISTRATOR');

IF @UserId IS NULL
BEGIN
    ROLLBACK TRANSACTION;
    THROW 50001, 'No registered account has that email. Register on the site first.', 1;
END;

IF NOT EXISTS (SELECT 1 FROM AspNetUserRoles WHERE UserId = @UserId AND RoleId = @RoleId)
    INSERT INTO AspNetUserRoles (UserId, RoleId) VALUES (@UserId, @RoleId);

COMMIT TRANSACTION;

-- Verification (no personal data beyond the role name and count).
SELECT r.Name AS role_name, COUNT(ur.UserId) AS members
FROM AspNetRoles AS r
LEFT JOIN AspNetUserRoles AS ur ON ur.RoleId = r.Id
GROUP BY r.Name;
