using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContractPlatform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UserHasManyParties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "Parties",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE p
                SET p.UserId = u.Id
                FROM Parties AS p
                INNER JOIN Users AS u ON u.PartyId = p.Id
                WHERE p.UserId IS NULL;
                """);

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Parties_PartyId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_PartyId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "PartyId",
                table: "Users");

            migrationBuilder.RenameColumn(
                name: "OwnerNationalId",
                table: "Users",
                newName: "NationalId");

            migrationBuilder.AddColumn<int>(
                name: "LegalType",
                table: "Users",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<string>(
                name: "SiamCode",
                table: "Users",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_NationalId",
                table: "Users",
                column: "NationalId",
                unique: true,
                filter: "[NationalId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Parties_UserId",
                table: "Parties",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Parties_Users_UserId",
                table: "Parties",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Parties_Users_UserId",
                table: "Parties");

            migrationBuilder.DropIndex(
                name: "IX_Users_NationalId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Parties_UserId",
                table: "Parties");

            migrationBuilder.DropColumn(
                name: "LegalType",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "SiamCode",
                table: "Users");

            migrationBuilder.RenameColumn(
                name: "NationalId",
                table: "Users",
                newName: "OwnerNationalId");

            migrationBuilder.AddColumn<Guid>(
                name: "PartyId",
                table: "Users",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE u
                SET u.PartyId = p.Id
                FROM Users AS u
                INNER JOIN (
                    SELECT UserId, MIN(Id) AS Id
                    FROM Parties
                    WHERE UserId IS NOT NULL
                    GROUP BY UserId
                ) AS p ON p.UserId = u.Id;
                """);

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Parties");

            migrationBuilder.CreateIndex(
                name: "IX_Users_PartyId",
                table: "Users",
                column: "PartyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Parties_PartyId",
                table: "Users",
                column: "PartyId",
                principalTable: "Parties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
