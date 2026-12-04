using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContractPlatform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPartyTypeContractRules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PartyTypeContractRules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FromPartyTypeId = table.Column<int>(type: "int", nullable: false),
                    ToPartyTypeId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PartyTypeContractRules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PartyTypeContractRules_PartyTypes_FromPartyTypeId",
                        column: x => x.FromPartyTypeId,
                        principalTable: "PartyTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PartyTypeContractRules_PartyTypes_ToPartyTypeId",
                        column: x => x.ToPartyTypeId,
                        principalTable: "PartyTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PartyTypeContractRules_FromPartyTypeId_ToPartyTypeId",
                table: "PartyTypeContractRules",
                columns: new[] { "FromPartyTypeId", "ToPartyTypeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PartyTypeContractRules_ToPartyTypeId",
                table: "PartyTypeContractRules",
                column: "ToPartyTypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PartyTypeContractRules");
        }
    }
}
