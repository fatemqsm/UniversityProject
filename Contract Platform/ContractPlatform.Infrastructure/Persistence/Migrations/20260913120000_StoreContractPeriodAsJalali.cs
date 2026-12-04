using ContractPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContractPlatform.Infrastructure.Persistence.Migrations
{
    [DbContext(typeof(ContractPlatformDbContext))]
    [Migration("20260913120000_StoreContractPeriodAsJalali")]
    public partial class StoreContractPeriodAsJalali : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            CreateJalaliHelpers(migrationBuilder);

            ConvertRequestDate(migrationBuilder, "StartDate");
            ConvertRequestDate(migrationBuilder, "EndDate");
            ConvertContractDate(migrationBuilder, "EffectiveFrom");
            ConvertContractDate(migrationBuilder, "EffectiveTo");

            DropJalaliHelpers(migrationBuilder);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            RevertContractDate(migrationBuilder, "EffectiveFrom");
            RevertContractDate(migrationBuilder, "EffectiveTo");
        }

        private static void ConvertRequestDate(MigrationBuilder migrationBuilder, string column)
        {
            migrationBuilder.Sql(
                $"""
                UPDATE [ContractRequests]
                SET [{column}] = dbo.CpGregorianToJalali(TRY_CONVERT(date, [{column}], 23))
                WHERE [{column}] IS NOT NULL AND TRY_CONVERT(date, [{column}], 23) IS NOT NULL AND YEAR(TRY_CONVERT(date, [{column}], 23)) >= 1600;
                """);
        }

        private static void ConvertContractDate(MigrationBuilder migrationBuilder, string column)
        {
            var temp = column + "Jalali";
            migrationBuilder.Sql($"ALTER TABLE [Contracts] ADD [{temp}] nvarchar(10) NULL;");
            migrationBuilder.Sql(
                $"""
                UPDATE [Contracts]
                SET [{temp}] = dbo.CpGregorianToJalali(CAST([{column}] AS date))
                WHERE [{column}] IS NOT NULL;
                """);
            migrationBuilder.Sql($"ALTER TABLE [Contracts] DROP COLUMN [{column}];");
            migrationBuilder.Sql($"EXEC sp_rename 'Contracts.{temp}', '{column}', 'COLUMN';");
        }

        private static void RevertContractDate(MigrationBuilder migrationBuilder, string column)
        {
            var temp = column + "Gregorian";
            migrationBuilder.Sql($"ALTER TABLE [Contracts] ADD [{temp}] datetime2 NULL;");
            migrationBuilder.Sql($"ALTER TABLE [Contracts] DROP COLUMN [{column}];");
            migrationBuilder.Sql($"EXEC sp_rename 'Contracts.{temp}', '{column}', 'COLUMN';");
        }

        private static void CreateJalaliHelpers(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                CREATE FUNCTION dbo.CpDiv(@a BIGINT, @b BIGINT)
                RETURNS BIGINT
                AS
                BEGIN
                    IF @b = 0 RETURN 0;
                    RETURN CAST(@a * 1.0 / @b AS BIGINT);
                END
                """);
            migrationBuilder.Sql(
                """
                CREATE FUNCTION dbo.CpMod(@a BIGINT, @b BIGINT)
                RETURNS BIGINT
                AS
                BEGIN
                    RETURN @a - dbo.CpDiv(@a, @b) * @b;
                END
                """);
            migrationBuilder.Sql(
                """
                CREATE FUNCTION dbo.CpG2D(@gy INT, @gm INT, @gd INT)
                RETURNS BIGINT
                AS
                BEGIN
                    DECLARE @d BIGINT =
                        dbo.CpDiv((@gy + dbo.CpDiv(@gm - 8, 6) + 100100) * 1461, 4)
                        + dbo.CpDiv(153 * dbo.CpMod(@gm + 9, 12) + 2, 5)
                        + @gd - 34840408;
                    RETURN @d - dbo.CpDiv(dbo.CpDiv(@gy + 100100 + dbo.CpDiv(@gm - 8, 6), 100) * 3, 4) + 752;
                END
                """);
            migrationBuilder.Sql(
                """
                CREATE FUNCTION dbo.CpGregorianToJalali(@g DATE)
                RETURNS CHAR(10)
                AS
                BEGIN
                    IF @g IS NULL RETURN NULL;

                    DECLARE @jdn BIGINT = dbo.CpG2D(YEAR(@g), MONTH(@g), DAY(@g));
                    DECLARE @j BIGINT = 4 * @jdn + 139361631;
                    SET @j = @j + dbo.CpDiv(dbo.CpDiv(4 * @jdn + 183187720, 146097) * 3, 4) * 4 - 3908;
                    DECLARE @i BIGINT = dbo.CpDiv(dbo.CpMod(@j, 1461), 4) * 5 + 308;
                    DECLARE @gm INT = CAST(dbo.CpMod(dbo.CpDiv(@i, 153), 12) AS INT) + 1;
                    DECLARE @gy INT = CAST(dbo.CpDiv(@j, 1461) AS INT) - 100100 + CAST(dbo.CpDiv(8 - @gm, 6) AS INT);
                    DECLARE @jy INT = @gy - 621;

                    DECLARE @breaks TABLE (idx INT, yr INT);
                    INSERT INTO @breaks(idx, yr) VALUES
                        (0, -61),(1, 9),(2, 38),(3, 199),(4, 426),(5, 686),(6, 756),(7, 818),(8, 1111),(9, 1181),
                        (10, 1210),(11, 1635),(12, 2060),(13, 2097),(14, 2192),(15, 2262),(16, 2324),(17, 2394),(18, 2456),(19, 3178);

                    DECLARE @leapJ INT = -14, @jp INT = -61, @jump INT = 0, @n INT, @jmBreak INT, @k INT = 1;
                    WHILE @k < 20
                    BEGIN
                        SELECT @jmBreak = yr FROM @breaks WHERE idx = @k;
                        SET @jump = @jmBreak - @jp;
                        IF @jy < @jmBreak BREAK;
                        SET @leapJ = @leapJ + CAST(dbo.CpDiv(@jump, 33) AS INT) * 8 + CAST(dbo.CpDiv(dbo.CpMod(@jump, 33), 4) AS INT);
                        SET @jp = @jmBreak;
                        SET @k = @k + 1;
                    END
                    SET @n = @jy - @jp;
                    SET @leapJ = @leapJ + CAST(dbo.CpDiv(@n, 33) AS INT) * 8 + CAST(dbo.CpDiv(dbo.CpMod(@n, 33) + 3, 4) AS INT);
                    IF CAST(dbo.CpMod(@jump, 33) AS INT) = 4 AND @jump - @n = 4 SET @leapJ = @leapJ + 1;
                    DECLARE @leapG INT = CAST(dbo.CpDiv(@gy, 4) AS INT) - CAST(dbo.CpDiv((dbo.CpDiv(@gy, 100) + 1) * 3, 4) AS INT) - 150;
                    DECLARE @march INT = 20 + @leapJ - @leapG;

                    DECLARE @leap INT;
                    IF @jump - @n < 6 SET @n = @n - @jump + CAST(dbo.CpDiv(@jump + 4, 33) AS INT) * 33;
                    SET @leap = CAST(dbo.CpMod(dbo.CpMod(@n + 1, 33) - 1, 4) AS INT);
                    IF @leap = -1 SET @leap = 4;

                    DECLARE @jdn1f BIGINT = dbo.CpG2D(@gy, 3, @march);
                    DECLARE @dayCount INT = CAST(@jdn - @jdn1f AS INT);
                    DECLARE @jm INT, @jd INT;
                    IF @dayCount >= 0
                    BEGIN
                        IF @dayCount <= 185
                        BEGIN
                            SET @jm = 1 + CAST(dbo.CpDiv(@dayCount, 31) AS INT);
                            SET @jd = CAST(dbo.CpMod(@dayCount, 31) AS INT) + 1;
                        END
                        ELSE
                        BEGIN
                            SET @dayCount = @dayCount - 186;
                            SET @jm = 7 + CAST(dbo.CpDiv(@dayCount, 30) AS INT);
                            SET @jd = CAST(dbo.CpMod(@dayCount, 30) AS INT) + 1;
                        END
                    END
                    ELSE
                    BEGIN
                        SET @jy = @jy - 1;
                        SET @dayCount = @dayCount + 179;
                        IF @leap = 1 SET @dayCount = @dayCount + 1;
                        SET @jm = 7 + CAST(dbo.CpDiv(@dayCount, 30) AS INT);
                        SET @jd = CAST(dbo.CpMod(@dayCount, 30) AS INT) + 1;
                    END

                    RETURN RIGHT('0000' + CAST(@jy AS VARCHAR(4)), 4) + '-' + RIGHT('00' + CAST(@jm AS VARCHAR(2)), 2) + '-' + RIGHT('00' + CAST(@jd AS VARCHAR(2)), 2);
                END
                """);
        }

        private static void DropJalaliHelpers(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP FUNCTION dbo.CpGregorianToJalali;");
            migrationBuilder.Sql("DROP FUNCTION dbo.CpG2D;");
            migrationBuilder.Sql("DROP FUNCTION dbo.CpMod;");
            migrationBuilder.Sql("DROP FUNCTION dbo.CpDiv;");
        }
    }
}
