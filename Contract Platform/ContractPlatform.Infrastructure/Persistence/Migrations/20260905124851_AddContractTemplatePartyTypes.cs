using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContractPlatform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddContractTemplatePartyTypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ContractTemplatePartyTypes",
                columns: table => new
                {
                    TemplateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PartyTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContractTemplatePartyTypes", x => new { x.TemplateId, x.PartyTypeId });
                    table.ForeignKey(
                        name: "FK_ContractTemplatePartyTypes_ContractTemplates_TemplateId",
                        column: x => x.TemplateId,
                        principalTable: "ContractTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ContractTemplatePartyTypes_PartyTypes_PartyTypeId",
                        column: x => x.PartyTypeId,
                        principalTable: "PartyTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ContractTemplatePartyTypes_PartyTypeId",
                table: "ContractTemplatePartyTypes",
                column: "PartyTypeId");

            migrationBuilder.Sql("""
                INSERT INTO [ContractTemplatePartyTypes] ([TemplateId], [PartyTypeId])
                SELECT [Id], [PartyTypeId]
                FROM [ContractTemplates]
                WHERE [PartyTypeId] > 0
                  AND NOT EXISTS (
                      SELECT 1
                      FROM [ContractTemplatePartyTypes] AS [j]
                      WHERE [j].[TemplateId] = [ContractTemplates].[Id]
                        AND [j].[PartyTypeId] = [ContractTemplates].[PartyTypeId]);
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContractTemplatePartyTypes");
        }
    }
}
