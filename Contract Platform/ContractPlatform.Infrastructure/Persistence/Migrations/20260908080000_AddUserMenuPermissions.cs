using ContractPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContractPlatform.Infrastructure.Persistence.Migrations
{
    [DbContext(typeof(ContractPlatformDbContext))]
    [Migration("20260908080000_AddUserMenuPermissions")]
    public partial class AddUserMenuPermissions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CanManageParties",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanManageTemplates",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            // Preserve previous menu UX: TenantAdmin (1) and Reviewer (3) could see setup menus.
            migrationBuilder.Sql(
                """
                UPDATE Users
                SET CanManageTemplates = 1,
                    CanManageParties = 1
                WHERE Role IN (1, 3);
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CanManageParties",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CanManageTemplates",
                table: "Users");
        }
    }
}
