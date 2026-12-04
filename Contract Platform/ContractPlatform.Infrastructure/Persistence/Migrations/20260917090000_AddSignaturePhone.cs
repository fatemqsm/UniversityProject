using ContractPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContractPlatform.Infrastructure.Persistence.Migrations
{
    [DbContext(typeof(ContractPlatformDbContext))]
    [Migration("20260917090000_AddSignaturePhone")]
    public partial class AddSignaturePhone : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Phone",
                table: "Signatures",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.Sql(
                """
                UPDATE s
                SET s.Phone = p.Phone
                FROM Signatures s
                INNER JOIN Parties p ON p.Id = s.PartyId
                WHERE s.Status = 2
                  AND s.Phone IS NULL
                  AND p.Phone IS NOT NULL
                  AND LTRIM(RTRIM(p.Phone)) <> N'';
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Phone",
                table: "Signatures");
        }
    }
}
