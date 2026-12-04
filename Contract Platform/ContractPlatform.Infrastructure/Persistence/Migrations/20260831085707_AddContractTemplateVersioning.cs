using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContractPlatform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddContractTemplateVersioning : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CurrentDraftVersionId",
                table: "ContractTemplates",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CurrentPublishedVersionId",
                table: "ContractTemplates",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "ContractTemplates",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PartyType",
                table: "ContractTemplates",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Scope",
                table: "ContractTemplates",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "ContractTemplates",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "TemplateVersionId",
                table: "Contracts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TemplateId",
                table: "ContractRequests",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TemplateVersionId",
                table: "ContractRequests",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ContractRequestAttachments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContractRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UploadedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UploadedByPartyId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FileName = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    StoragePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    SizeBytes = table.Column<long>(type: "bigint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContractRequestAttachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContractRequestAttachments_ContractRequests_ContractRequestId",
                        column: x => x.ContractRequestId,
                        principalTable: "ContractRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ContractRequestComments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContractRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PartyId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Body = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContractRequestComments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContractRequestComments_ContractRequests_ContractRequestId",
                        column: x => x.ContractRequestId,
                        principalTable: "ContractRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ContractRequestFieldValues",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContractRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FieldId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FieldKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContractRequestFieldValues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContractRequestFieldValues_ContractRequests_ContractRequestId",
                        column: x => x.ContractRequestId,
                        principalTable: "ContractRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ContractTemplateVersions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TemplateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VersionNumber = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ContentHtml = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PublishedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContractTemplateVersions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContractTemplateVersions_ContractTemplates_TemplateId",
                        column: x => x.TemplateId,
                        principalTable: "ContractTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ContractTemplateSteps",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TemplateVersionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContractTemplateSteps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContractTemplateSteps_ContractTemplateVersions_TemplateVersionId",
                        column: x => x.TemplateVersionId,
                        principalTable: "ContractTemplateVersions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ContractTemplateFields",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TemplateVersionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StepId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Key = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Label = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FieldType = table.Column<int>(type: "int", nullable: false),
                    Source = table.Column<int>(type: "int", nullable: false),
                    Required = table.Column<bool>(type: "bit", nullable: false),
                    Editable = table.Column<bool>(type: "bit", nullable: false),
                    DefaultValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Placeholder = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    ValidationJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OptionsJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContractTemplateFields", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContractTemplateFields_ContractTemplateSteps_StepId",
                        column: x => x.StepId,
                        principalTable: "ContractTemplateSteps",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ContractTemplateFields_ContractTemplateVersions_TemplateVersionId",
                        column: x => x.TemplateVersionId,
                        principalTable: "ContractTemplateVersions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ContractTemplates_TenantId_Scope_OwnerPartyId_PartyType_Status",
                table: "ContractTemplates",
                columns: new[] { "TenantId", "Scope", "OwnerPartyId", "PartyType", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_ContractRequests_TemplateVersionId",
                table: "ContractRequests",
                column: "TemplateVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractRequestAttachments_ContractRequestId",
                table: "ContractRequestAttachments",
                column: "ContractRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractRequestComments_ContractRequestId_CreatedAt",
                table: "ContractRequestComments",
                columns: new[] { "ContractRequestId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ContractRequestFieldValues_ContractRequestId_FieldKey",
                table: "ContractRequestFieldValues",
                columns: new[] { "ContractRequestId", "FieldKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContractTemplateFields_StepId_DisplayOrder",
                table: "ContractTemplateFields",
                columns: new[] { "StepId", "DisplayOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_ContractTemplateFields_TemplateVersionId_Key",
                table: "ContractTemplateFields",
                columns: new[] { "TemplateVersionId", "Key" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContractTemplateSteps_TemplateVersionId_DisplayOrder",
                table: "ContractTemplateSteps",
                columns: new[] { "TemplateVersionId", "DisplayOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_ContractTemplateVersions_TemplateId_VersionNumber",
                table: "ContractTemplateVersions",
                columns: new[] { "TemplateId", "VersionNumber" },
                unique: true);

            migrationBuilder.Sql("""
                UPDATE ContractTemplates
                SET
                    PartyType = 1,
                    Scope = CASE WHEN OwnerPartyId IS NULL THEN 1 ELSE 2 END,
                    Status = CASE WHEN IsActive = 1 THEN 2 ELSE 3 END
                WHERE PartyType = 0 OR Scope = 0 OR Status = 0;

                INSERT INTO ContractTemplateVersions
                    (Id, TemplateId, VersionNumber, Status, ContentHtml, PublishedAt, CreatedByUserId, CreatedAt, UpdatedAt, TenantId)
                SELECT
                    NEWID(),
                    t.Id,
                    CASE WHEN t.Version < 1 THEN 1 ELSE t.Version END,
                    2,
                    t.Body,
                    SYSUTCDATETIME(),
                    '00000000-0000-0000-0000-000000000000',
                    t.CreatedAt,
                    NULL,
                    t.TenantId
                FROM ContractTemplates t
                WHERE NOT EXISTS (
                    SELECT 1 FROM ContractTemplateVersions v WHERE v.TemplateId = t.Id);

                UPDATE t
                SET CurrentPublishedVersionId = v.Id
                FROM ContractTemplates t
                INNER JOIN ContractTemplateVersions v ON v.TemplateId = t.Id
                WHERE t.CurrentPublishedVersionId IS NULL;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContractRequestAttachments");

            migrationBuilder.DropTable(
                name: "ContractRequestComments");

            migrationBuilder.DropTable(
                name: "ContractRequestFieldValues");

            migrationBuilder.DropTable(
                name: "ContractTemplateFields");

            migrationBuilder.DropTable(
                name: "ContractTemplateSteps");

            migrationBuilder.DropTable(
                name: "ContractTemplateVersions");

            migrationBuilder.DropIndex(
                name: "IX_ContractTemplates_TenantId_Scope_OwnerPartyId_PartyType_Status",
                table: "ContractTemplates");

            migrationBuilder.DropIndex(
                name: "IX_ContractRequests_TemplateVersionId",
                table: "ContractRequests");

            migrationBuilder.DropColumn(
                name: "CurrentDraftVersionId",
                table: "ContractTemplates");

            migrationBuilder.DropColumn(
                name: "CurrentPublishedVersionId",
                table: "ContractTemplates");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "ContractTemplates");

            migrationBuilder.DropColumn(
                name: "PartyType",
                table: "ContractTemplates");

            migrationBuilder.DropColumn(
                name: "Scope",
                table: "ContractTemplates");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "ContractTemplates");

            migrationBuilder.DropColumn(
                name: "TemplateVersionId",
                table: "Contracts");

            migrationBuilder.DropColumn(
                name: "TemplateId",
                table: "ContractRequests");

            migrationBuilder.DropColumn(
                name: "TemplateVersionId",
                table: "ContractRequests");
        }
    }
}
