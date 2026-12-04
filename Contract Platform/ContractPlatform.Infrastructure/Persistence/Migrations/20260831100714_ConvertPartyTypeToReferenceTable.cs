using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContractPlatform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ConvertPartyTypeToReferenceTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PartyTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PartyTypes", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PartyTypes_Code",
                table: "PartyTypes",
                column: "Code",
                unique: true);

            migrationBuilder.Sql(
                """
                SET IDENTITY_INSERT [PartyTypes] ON;
                INSERT INTO [PartyTypes] ([Id], [Code], [Name], [Description], [IsActive], [DisplayOrder], [CreatedAt], [UpdatedAt])
                VALUES
                    (1, N'HEALTHCARE_CENTER', N'Healthcare Center', NULL, 1, 1, SYSUTCDATETIME(), NULL),
                    (2, N'INSURANCE_COMPANY', N'Insurance Company', NULL, 1, 2, SYSUTCDATETIME(), NULL),
                    (3, N'BANK', N'Bank', NULL, 1, 3, SYSUTCDATETIME(), NULL),
                    (4, N'OTHER_ORGANIZATION', N'Other Organization', NULL, 1, 4, SYSUTCDATETIME(), NULL),
                    (5, N'PHARMACY', N'Pharmacy', NULL, 1, 5, SYSUTCDATETIME(), NULL),
                    (6, N'CLINIC', N'Clinic', NULL, 1, 6, SYSUTCDATETIME(), NULL),
                    (7, N'HOSPITAL', N'Hospital', NULL, 1, 7, SYSUTCDATETIME(), NULL),
                    (8, N'LABORATORY', N'Laboratory', NULL, 1, 8, SYSUTCDATETIME(), NULL),
                    (9, N'DOCTOR', N'Doctor', NULL, 1, 9, SYSUTCDATETIME(), NULL);
                SET IDENTITY_INSERT [PartyTypes] OFF;
                DBCC CHECKIDENT (N'PartyTypes', RESEED, 9);
                """);

            migrationBuilder.RenameColumn(
                name: "Type",
                table: "Parties",
                newName: "PartyTypeId");

            migrationBuilder.RenameColumn(
                name: "PartyType",
                table: "ContractTemplates",
                newName: "PartyTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_ContractTemplates_TenantId_Scope_OwnerPartyId_PartyType_Status",
                table: "ContractTemplates",
                newName: "IX_ContractTemplates_TenantId_Scope_OwnerPartyId_PartyTypeId_Status");

            migrationBuilder.Sql(
                """
                UPDATE [Parties]
                SET [PartyTypeId] = 1
                WHERE [PartyTypeId] NOT IN (SELECT [Id] FROM [PartyTypes]);

                UPDATE [ContractTemplates]
                SET [PartyTypeId] = 1
                WHERE [PartyTypeId] NOT IN (SELECT [Id] FROM [PartyTypes]);

                IF EXISTS (
                    SELECT 1 FROM [Parties] p
                    WHERE NOT EXISTS (SELECT 1 FROM [PartyTypes] t WHERE t.[Id] = p.[PartyTypeId]))
                    THROW 50001, N'Party.PartyTypeId backfill failed: orphan Party rows remain.', 1;

                IF EXISTS (
                    SELECT 1 FROM [ContractTemplates] t
                    WHERE NOT EXISTS (SELECT 1 FROM [PartyTypes] p WHERE p.[Id] = t.[PartyTypeId]))
                    THROW 50002, N'ContractTemplate.PartyTypeId backfill failed: orphan template rows remain.', 1;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_Parties_PartyTypeId",
                table: "Parties",
                column: "PartyTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractTemplates_PartyTypeId",
                table: "ContractTemplates",
                column: "PartyTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_ContractTemplates_PartyTypes_PartyTypeId",
                table: "ContractTemplates",
                column: "PartyTypeId",
                principalTable: "PartyTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Parties_PartyTypes_PartyTypeId",
                table: "Parties",
                column: "PartyTypeId",
                principalTable: "PartyTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContractTemplates_PartyTypes_PartyTypeId",
                table: "ContractTemplates");

            migrationBuilder.DropForeignKey(
                name: "FK_Parties_PartyTypes_PartyTypeId",
                table: "Parties");

            migrationBuilder.DropTable(
                name: "PartyTypes");

            migrationBuilder.DropIndex(
                name: "IX_Parties_PartyTypeId",
                table: "Parties");

            migrationBuilder.DropIndex(
                name: "IX_ContractTemplates_PartyTypeId",
                table: "ContractTemplates");

            migrationBuilder.RenameColumn(
                name: "PartyTypeId",
                table: "Parties",
                newName: "Type");

            migrationBuilder.RenameColumn(
                name: "PartyTypeId",
                table: "ContractTemplates",
                newName: "PartyType");

            migrationBuilder.RenameIndex(
                name: "IX_ContractTemplates_TenantId_Scope_OwnerPartyId_PartyTypeId_Status",
                table: "ContractTemplates",
                newName: "IX_ContractTemplates_TenantId_Scope_OwnerPartyId_PartyType_Status");
        }
    }
}
