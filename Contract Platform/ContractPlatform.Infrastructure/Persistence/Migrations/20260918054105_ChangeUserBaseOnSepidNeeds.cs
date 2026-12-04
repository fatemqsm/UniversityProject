using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContractPlatform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ChangeUserBaseOnSepidNeeds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SepicUserId",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_SepicUserId",
                table: "Users",
                column: "SepicUserId",
                unique: true,
                filter: "[SepicUserId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Users_SepicUserId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "SepicUserId",
                table: "Users");
        }
    }
}
