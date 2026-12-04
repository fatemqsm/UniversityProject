using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContractPlatform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddUserUsername : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Separate batches: SQL Server compiles each batch before ADD COLUMN is visible.
            migrationBuilder.Sql("""
                IF COL_LENGTH('dbo.Users', 'Username') IS NULL
                    ALTER TABLE [Users] ADD [Username] nvarchar(100) NULL;
                """);

            migrationBuilder.Sql("""
                ;WITH Source AS (
                    SELECT
                        Id,
                        LOWER(LEFT(
                            Email,
                            CASE
                                WHEN CHARINDEX('@', Email) > 1 THEN CHARINDEX('@', Email) - 1
                                ELSE LEN(Email)
                            END)) AS BaseUsername
                    FROM Users
                ),
                Ranked AS (
                    SELECT
                        Id,
                        BaseUsername,
                        ROW_NUMBER() OVER (PARTITION BY BaseUsername ORDER BY Id) AS rn
                    FROM Source
                ),
                Proposed AS (
                    SELECT
                        Id,
                        CASE
                            WHEN rn = 1 THEN LEFT(BaseUsername, 100)
                            ELSE LEFT(
                                BaseUsername + N'_' + LEFT(REPLACE(CONVERT(nvarchar(36), Id), N'-', N''), 12),
                                100)
                        END AS Candidate
                    FROM Ranked
                ),
                Deduped AS (
                    SELECT
                        Id,
                        Candidate,
                        ROW_NUMBER() OVER (PARTITION BY Candidate ORDER BY Id) AS crn
                    FROM Proposed
                )
                UPDATE u
                SET Username = CASE
                    WHEN d.crn = 1 THEN d.Candidate
                    ELSE LEFT(
                        d.Candidate + N'_' + LEFT(REPLACE(CONVERT(nvarchar(36), d.Id), N'-', N''), 8),
                        100)
                END
                FROM Users u
                INNER JOIN Deduped d ON u.Id = d.Id;
                """);

            migrationBuilder.Sql("""
                ALTER TABLE [Users] ALTER COLUMN [Username] nvarchar(100) NOT NULL;
                """);

            migrationBuilder.Sql("""
                IF NOT EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE name = N'IX_Users_Username'
                      AND object_id = OBJECT_ID(N'dbo.Users'))
                BEGIN
                    CREATE UNIQUE INDEX [IX_Users_Username] ON [Users] ([Username]);
                END
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE name = N'IX_Users_Username'
                      AND object_id = OBJECT_ID(N'dbo.Users'))
                    DROP INDEX [IX_Users_Username] ON [Users];
                """);

            migrationBuilder.Sql("""
                IF COL_LENGTH('dbo.Users', 'Username') IS NOT NULL
                    ALTER TABLE [Users] DROP COLUMN [Username];
                """);
        }
    }
}
