using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContractPlatform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ChangeContractRequestComment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContractRequestComments_Users_UserId",
                table: "ContractRequestComments");

            migrationBuilder.DropIndex(
                name: "IX_ContractRequestComments_UserId",
                table: "ContractRequestComments");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "ContractRequests");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "ContractRequestComments");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "ContractRequests",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "ContractRequestComments",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_ContractRequestComments_UserId",
                table: "ContractRequestComments",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_ContractRequestComments_Users_UserId",
                table: "ContractRequestComments",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
