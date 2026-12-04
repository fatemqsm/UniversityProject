using ContractPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContractPlatform.Infrastructure.Persistence.Migrations
{
    [DbContext(typeof(ContractPlatformDbContext))]
    [Migration("20260909080000_AddRequiresPayment")]
    public partial class AddRequiresPayment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "RequiresPayment",
                table: "ContractRequests",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresPayment",
                table: "Contracts",
                type: "bit",
                nullable: false,
                defaultValue: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RequiresPayment",
                table: "ContractRequests");

            migrationBuilder.DropColumn(
                name: "RequiresPayment",
                table: "Contracts");
        }
    }
}
