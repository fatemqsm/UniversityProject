using ContractPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContractPlatform.Infrastructure.Persistence.Migrations
{
    [DbContext(typeof(ContractPlatformDbContext))]
    [Migration("20260912153000_AddRequesterManagesContract")]
    public partial class AddRequesterManagesContract : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "RequesterManagesContract",
                table: "ContractRequests",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RequesterManagesContract",
                table: "Contracts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.Sql(
                """
                IF NOT EXISTS (
                    SELECT 1 FROM Permissions WHERE Code = N'REQUESTER_CONTRACT_MANAGEMENT')
                INSERT INTO Permissions (Code, Name, CreatedAt)
                VALUES (N'REQUESTER_CONTRACT_MANAGEMENT', N'تکمیل قرارداد توسط متقاضی', GETUTCDATE());
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RequesterManagesContract",
                table: "ContractRequests");

            migrationBuilder.DropColumn(
                name: "RequesterManagesContract",
                table: "Contracts");

            migrationBuilder.Sql(
                """
                DELETE FROM UserPermissions
                WHERE PermissionId IN (
                    SELECT Id FROM Permissions WHERE Code = N'REQUESTER_CONTRACT_MANAGEMENT');
                DELETE FROM Permissions WHERE Code = N'REQUESTER_CONTRACT_MANAGEMENT';
                """);
        }
    }
}
