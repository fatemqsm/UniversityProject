using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContractPlatform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class TenantScopedPartyTypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PartyTypeContractRules_PartyTypes_FromPartyTypeId",
                table: "PartyTypeContractRules");

            migrationBuilder.DropForeignKey(
                name: "FK_PartyTypeContractRules_PartyTypes_ToPartyTypeId",
                table: "PartyTypeContractRules");

            migrationBuilder.DropIndex(
                name: "IX_PartyTypes_Code",
                table: "PartyTypes");

            migrationBuilder.DropIndex(
                name: "IX_PartyTypeContractRules_FromPartyTypeId_ToPartyTypeId",
                table: "PartyTypeContractRules");

            migrationBuilder.DropIndex(
                name: "IX_PartyTypeContractRules_ToPartyTypeId",
                table: "PartyTypeContractRules");

            // ConvertPartyTypeToReferenceTable inserted global party types without a tenant. They cannot
            // get one here, so they are removed; DbSeeder / CreateTenant give every tenant its own set.
            // Intended for a fresh database: stop instead of deleting types that parties or templates use.
            migrationBuilder.Sql(
                """
                IF EXISTS (SELECT 1 FROM [Parties]) OR EXISTS (SELECT 1 FROM [ContractTemplates])
                    THROW 50010, N'TenantScopedPartyTypes requires a database without parties or templates: existing party types cannot be assigned to a tenant.', 1;

                DELETE FROM [PartyTypeContractRules];
                DELETE FROM [PartyTypes];
                """);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                table: "PartyTypes",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                table: "PartyTypeContractRules",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddUniqueConstraint(
                name: "AK_PartyTypes_TenantId_Id",
                table: "PartyTypes",
                columns: new[] { "TenantId", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_PartyTypes_TenantId_Code",
                table: "PartyTypes",
                columns: new[] { "TenantId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PartyTypeContractRules_TenantId_FromPartyTypeId_ToPartyTypeId",
                table: "PartyTypeContractRules",
                columns: new[] { "TenantId", "FromPartyTypeId", "ToPartyTypeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PartyTypeContractRules_TenantId_ToPartyTypeId",
                table: "PartyTypeContractRules",
                columns: new[] { "TenantId", "ToPartyTypeId" });

            migrationBuilder.AddForeignKey(
                name: "FK_PartyTypeContractRules_PartyTypes_TenantId_FromPartyTypeId",
                table: "PartyTypeContractRules",
                columns: new[] { "TenantId", "FromPartyTypeId" },
                principalTable: "PartyTypes",
                principalColumns: new[] { "TenantId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PartyTypeContractRules_PartyTypes_TenantId_ToPartyTypeId",
                table: "PartyTypeContractRules",
                columns: new[] { "TenantId", "ToPartyTypeId" },
                principalTable: "PartyTypes",
                principalColumns: new[] { "TenantId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PartyTypeContractRules_Tenants_TenantId",
                table: "PartyTypeContractRules",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PartyTypes_Tenants_TenantId",
                table: "PartyTypes",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PartyTypeContractRules_PartyTypes_TenantId_FromPartyTypeId",
                table: "PartyTypeContractRules");

            migrationBuilder.DropForeignKey(
                name: "FK_PartyTypeContractRules_PartyTypes_TenantId_ToPartyTypeId",
                table: "PartyTypeContractRules");

            migrationBuilder.DropForeignKey(
                name: "FK_PartyTypeContractRules_Tenants_TenantId",
                table: "PartyTypeContractRules");

            migrationBuilder.DropForeignKey(
                name: "FK_PartyTypes_Tenants_TenantId",
                table: "PartyTypes");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_PartyTypes_TenantId_Id",
                table: "PartyTypes");

            migrationBuilder.DropIndex(
                name: "IX_PartyTypes_TenantId_Code",
                table: "PartyTypes");

            migrationBuilder.DropIndex(
                name: "IX_PartyTypeContractRules_TenantId_FromPartyTypeId_ToPartyTypeId",
                table: "PartyTypeContractRules");

            migrationBuilder.DropIndex(
                name: "IX_PartyTypeContractRules_TenantId_ToPartyTypeId",
                table: "PartyTypeContractRules");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "PartyTypes");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "PartyTypeContractRules");

            migrationBuilder.CreateIndex(
                name: "IX_PartyTypes_Code",
                table: "PartyTypes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PartyTypeContractRules_FromPartyTypeId_ToPartyTypeId",
                table: "PartyTypeContractRules",
                columns: new[] { "FromPartyTypeId", "ToPartyTypeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PartyTypeContractRules_ToPartyTypeId",
                table: "PartyTypeContractRules",
                column: "ToPartyTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_PartyTypeContractRules_PartyTypes_FromPartyTypeId",
                table: "PartyTypeContractRules",
                column: "FromPartyTypeId",
                principalTable: "PartyTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PartyTypeContractRules_PartyTypes_ToPartyTypeId",
                table: "PartyTypeContractRules",
                column: "ToPartyTypeId",
                principalTable: "PartyTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
