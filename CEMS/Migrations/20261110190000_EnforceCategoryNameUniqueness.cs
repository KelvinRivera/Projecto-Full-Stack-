using CEMS.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CEMS.Migrations
{
    /// <summary>
    /// Lesson 8 — BR-CAT-001 / FR-ADM-005-006.
    /// Bounds Categories.Name to 100 characters, gives it explicit case-insensitive comparison
    /// semantics, and adds the unique IX_Categories_Name index. The Event→Category Restrict FK,
    /// Registration relationships, Event constraints, and Identity tables are untouched.
    ///
    /// Hand-authored (dotnet ef was unavailable in the authoring environment) with one branch per
    /// provider, because Development runs on SQLite and the test fixture runs on SQL Server.
    /// Run the preflight duplicate/length queries from docs/Project1-Traceability.md first.
    /// </summary>
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20261110190000_EnforceCategoryNameUniqueness")]
    public partial class EnforceCategoryNameUniqueness : Migration
    {
        private const string SqlServerProvider = "Microsoft.EntityFrameworkCore.SqlServer";

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            if (ActiveProvider == SqlServerProvider)
            {
                migrationBuilder.AlterColumn<string>(
                    name: "Name",
                    table: "Categories",
                    type: "nvarchar(100)",
                    maxLength: 100,
                    nullable: false,
                    collation: ApplicationDbContext.CategoryNameCollation,
                    oldClrType: typeof(string),
                    oldType: "TEXT");

                migrationBuilder.CreateIndex(
                    name: ApplicationDbContext.CategoryNameIndex,
                    table: "Categories",
                    column: "Name",
                    unique: true);
            }
            else
            {
                // SQLite cannot ALTER a column without a table rebuild (which EF only performs when the
                // migration has a target model). A unique index whose key uses COLLATE NOCASE enforces
                // case-insensitive uniqueness without touching the table or Event references.
                migrationBuilder.Sql(
                    $"CREATE UNIQUE INDEX \"{ApplicationDbContext.CategoryNameIndex}\" " +
                    "ON \"Categories\" (\"Name\" COLLATE NOCASE);");
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: ApplicationDbContext.CategoryNameIndex,
                table: "Categories");

            if (ActiveProvider == SqlServerProvider)
            {
                migrationBuilder.AlterColumn<string>(
                    name: "Name",
                    table: "Categories",
                    type: "TEXT",
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "nvarchar(100)",
                    oldMaxLength: 100,
                    oldCollation: ApplicationDbContext.CategoryNameCollation);
            }
        }
    }
}
