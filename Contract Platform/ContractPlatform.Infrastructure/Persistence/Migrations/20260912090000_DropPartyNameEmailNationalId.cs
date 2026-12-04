using ContractPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContractPlatform.Infrastructure.Persistence.Migrations
{
    [DbContext(typeof(ContractPlatformDbContext))]
    [Migration("20260912090000_DropPartyNameEmailNationalId")]
    public partial class DropPartyNameEmailNationalId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                UPDATE u
                SET u.NationalId = p.NationalId
                FROM Users u
                INNER JOIN Parties p ON p.UserId = u.Id
                WHERE (u.NationalId IS NULL OR LTRIM(RTRIM(u.NationalId)) = N'')
                  AND p.NationalId IS NOT NULL AND LTRIM(RTRIM(p.NationalId)) <> N'';
                """);

            migrationBuilder.DropIndex(
                name: "IX_Parties_Name",
                table: "Parties");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "Parties");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Parties");

            migrationBuilder.DropColumn(
                name: "NationalId",
                table: "Parties");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Parties",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Parties",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NationalId",
                table: "Parties",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.Sql(
                """
                UPDATE p
                SET p.Name = u.DisplayName,
                    p.Email = u.Email,
                    p.NationalId = u.NationalId
                FROM Parties p
                INNER JOIN Users u ON u.Id = p.UserId;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_Parties_Name",
                table: "Parties",
                column: "Name");
        }
    }
}
