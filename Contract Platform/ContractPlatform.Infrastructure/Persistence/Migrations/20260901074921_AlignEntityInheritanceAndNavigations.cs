using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContractPlatform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AlignEntityInheritanceAndNavigations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DECLARE @now datetime2 = SYSUTCDATETIME();
                DECLARE @otherTypeId int = (SELECT TOP (1) [Id] FROM [PartyTypes] WHERE [Code] = N'OTHER_ORGANIZATION');
                IF @otherTypeId IS NULL
                    THROW 50001, 'Party type OTHER_ORGANIZATION is required before restoring missing parties.', 1;

                ;WITH Missing AS (
                    SELECT r.[TargetPartyId] AS [PartyId], r.[TenantId] FROM [ContractRequests] AS r
                    UNION ALL
                    SELECT r.[RequesterPartyId], r.[TenantId] FROM [ContractRequests] AS r
                    UNION ALL
                    SELECT c.[TargetPartyId], c.[TenantId] FROM [Contracts] AS c
                    UNION ALL
                    SELECT c.[RequesterPartyId], c.[TenantId] FROM [Contracts] AS c
                    UNION ALL
                    SELECT t.[OwnerPartyId], t.[TenantId] FROM [ContractTemplates] AS t WHERE t.[OwnerPartyId] IS NOT NULL
                    UNION ALL
                    SELECT a.[DecidedByPartyId], a.[TenantId] FROM [Approvals] AS a
                    UNION ALL
                    SELECT s.[PartyId], s.[TenantId] FROM [Signatures] AS s
                    UNION ALL
                    SELECT v.[CreatedByPartyId], v.[TenantId] FROM [ContractVersions] AS v
                    UNION ALL
                    SELECT c.[PartyId], r.[TenantId]
                    FROM [ContractRequestComments] AS c
                    INNER JOIN [ContractRequests] AS r ON r.[Id] = c.[ContractRequestId]
                    WHERE c.[PartyId] IS NOT NULL
                    UNION ALL
                    SELECT a.[UploadedByPartyId], r.[TenantId]
                    FROM [ContractRequestAttachments] AS a
                    INNER JOIN [ContractRequests] AS r ON r.[Id] = a.[ContractRequestId]
                    WHERE a.[UploadedByPartyId] IS NOT NULL
                )
                INSERT INTO [Parties] ([Id], [Name], [PartyTypeId], [TenantId], [IsActive], [CreatedAt])
                SELECT
                    m.[PartyId],
                    N'طرف قرارداد بازیابی‌شده',
                    @otherTypeId,
                    MIN(m.[TenantId]),
                    1,
                    @now
                FROM Missing AS m
                WHERE m.[PartyId] IS NOT NULL
                  AND m.[PartyId] <> '00000000-0000-0000-0000-000000000000'
                  AND NOT EXISTS (SELECT 1 FROM [Parties] AS p WHERE p.[Id] = m.[PartyId])
                GROUP BY m.[PartyId];
                """);

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "Signatures");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "Documents");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "ContractVersions");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "ContractTemplateVersions");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "ContractTemplateSteps");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "ContractTemplateFields");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "ContractRequestFieldValues");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "ContractRequestComments");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "ContractRequestAttachments");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "Approvals");

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedByUserId",
                table: "ContractTemplateVersions",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.Sql("""
                UPDATE [ContractTemplateVersions]
                SET [CreatedByUserId] = NULL
                WHERE [CreatedByUserId] = '00000000-0000-0000-0000-000000000000'
                """);

            migrationBuilder.CreateIndex(
                name: "IX_Users_PartyId",
                table: "Users",
                column: "PartyId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_TenantId",
                table: "Users",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Signatures_PartyId",
                table: "Signatures",
                column: "PartyId");

            migrationBuilder.CreateIndex(
                name: "IX_Signatures_SignedByUserId",
                table: "Signatures",
                column: "SignedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_ContractVersionId",
                table: "Documents",
                column: "ContractVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractVersions_CreatedByPartyId",
                table: "ContractVersions",
                column: "CreatedByPartyId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractVersions_CreatedByUserId",
                table: "ContractVersions",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractTemplateVersions_CreatedByUserId",
                table: "ContractTemplateVersions",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractTemplates_CurrentDraftVersionId",
                table: "ContractTemplates",
                column: "CurrentDraftVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractTemplates_CurrentPublishedVersionId",
                table: "ContractTemplates",
                column: "CurrentPublishedVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractTemplates_OwnerPartyId",
                table: "ContractTemplates",
                column: "OwnerPartyId");

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_ContractRequestId",
                table: "Contracts",
                column: "ContractRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_RequesterPartyId",
                table: "Contracts",
                column: "RequesterPartyId");

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_TargetPartyId",
                table: "Contracts",
                column: "TargetPartyId");

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_TemplateId",
                table: "Contracts",
                column: "TemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_TemplateVersionId",
                table: "Contracts",
                column: "TemplateVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractRequests_CreatedByUserId",
                table: "ContractRequests",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractRequests_RequesterPartyId",
                table: "ContractRequests",
                column: "RequesterPartyId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractRequests_ResultingContractId",
                table: "ContractRequests",
                column: "ResultingContractId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractRequests_TargetPartyId",
                table: "ContractRequests",
                column: "TargetPartyId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractRequests_TemplateId",
                table: "ContractRequests",
                column: "TemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractRequestFieldValues_FieldId",
                table: "ContractRequestFieldValues",
                column: "FieldId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractRequestComments_PartyId",
                table: "ContractRequestComments",
                column: "PartyId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractRequestComments_UserId",
                table: "ContractRequestComments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractRequestAttachments_UploadedByPartyId",
                table: "ContractRequestAttachments",
                column: "UploadedByPartyId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractRequestAttachments_UploadedByUserId",
                table: "ContractRequestAttachments",
                column: "UploadedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_ContractId",
                table: "AuditLogs",
                column: "ContractId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_UserId",
                table: "AuditLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Approvals_ContractId",
                table: "Approvals",
                column: "ContractId");

            migrationBuilder.CreateIndex(
                name: "IX_Approvals_DecidedByPartyId",
                table: "Approvals",
                column: "DecidedByPartyId");

            migrationBuilder.CreateIndex(
                name: "IX_Approvals_DecidedByUserId",
                table: "Approvals",
                column: "DecidedByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Approvals_Contracts_ContractId",
                table: "Approvals",
                column: "ContractId",
                principalTable: "Contracts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Approvals_Parties_DecidedByPartyId",
                table: "Approvals",
                column: "DecidedByPartyId",
                principalTable: "Parties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Approvals_Users_DecidedByUserId",
                table: "Approvals",
                column: "DecidedByUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AuditLogs_Contracts_ContractId",
                table: "AuditLogs",
                column: "ContractId",
                principalTable: "Contracts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AuditLogs_Tenants_TenantId",
                table: "AuditLogs",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AuditLogs_Users_UserId",
                table: "AuditLogs",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ContractRequestAttachments_Parties_UploadedByPartyId",
                table: "ContractRequestAttachments",
                column: "UploadedByPartyId",
                principalTable: "Parties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ContractRequestAttachments_Users_UploadedByUserId",
                table: "ContractRequestAttachments",
                column: "UploadedByUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ContractRequestComments_Parties_PartyId",
                table: "ContractRequestComments",
                column: "PartyId",
                principalTable: "Parties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ContractRequestComments_Users_UserId",
                table: "ContractRequestComments",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ContractRequestFieldValues_ContractTemplateFields_FieldId",
                table: "ContractRequestFieldValues",
                column: "FieldId",
                principalTable: "ContractTemplateFields",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ContractRequests_ContractTemplateVersions_TemplateVersionId",
                table: "ContractRequests",
                column: "TemplateVersionId",
                principalTable: "ContractTemplateVersions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ContractRequests_ContractTemplates_TemplateId",
                table: "ContractRequests",
                column: "TemplateId",
                principalTable: "ContractTemplates",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ContractRequests_Contracts_ResultingContractId",
                table: "ContractRequests",
                column: "ResultingContractId",
                principalTable: "Contracts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ContractRequests_Parties_RequesterPartyId",
                table: "ContractRequests",
                column: "RequesterPartyId",
                principalTable: "Parties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ContractRequests_Parties_TargetPartyId",
                table: "ContractRequests",
                column: "TargetPartyId",
                principalTable: "Parties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ContractRequests_Tenants_TenantId",
                table: "ContractRequests",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ContractRequests_Users_CreatedByUserId",
                table: "ContractRequests",
                column: "CreatedByUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Contracts_ContractRequests_ContractRequestId",
                table: "Contracts",
                column: "ContractRequestId",
                principalTable: "ContractRequests",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Contracts_ContractTemplateVersions_TemplateVersionId",
                table: "Contracts",
                column: "TemplateVersionId",
                principalTable: "ContractTemplateVersions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Contracts_ContractTemplates_TemplateId",
                table: "Contracts",
                column: "TemplateId",
                principalTable: "ContractTemplates",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Contracts_Parties_RequesterPartyId",
                table: "Contracts",
                column: "RequesterPartyId",
                principalTable: "Parties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Contracts_Parties_TargetPartyId",
                table: "Contracts",
                column: "TargetPartyId",
                principalTable: "Parties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Contracts_Tenants_TenantId",
                table: "Contracts",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ContractTemplates_ContractTemplateVersions_CurrentDraftVersionId",
                table: "ContractTemplates",
                column: "CurrentDraftVersionId",
                principalTable: "ContractTemplateVersions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ContractTemplates_ContractTemplateVersions_CurrentPublishedVersionId",
                table: "ContractTemplates",
                column: "CurrentPublishedVersionId",
                principalTable: "ContractTemplateVersions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ContractTemplates_Parties_OwnerPartyId",
                table: "ContractTemplates",
                column: "OwnerPartyId",
                principalTable: "Parties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ContractTemplates_Tenants_TenantId",
                table: "ContractTemplates",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ContractTemplateVersions_Users_CreatedByUserId",
                table: "ContractTemplateVersions",
                column: "CreatedByUserId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ContractVersions_Parties_CreatedByPartyId",
                table: "ContractVersions",
                column: "CreatedByPartyId",
                principalTable: "Parties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ContractVersions_Users_CreatedByUserId",
                table: "ContractVersions",
                column: "CreatedByUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Documents_ContractVersions_ContractVersionId",
                table: "Documents",
                column: "ContractVersionId",
                principalTable: "ContractVersions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Parties_Tenants_TenantId",
                table: "Parties",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Signatures_Parties_PartyId",
                table: "Signatures",
                column: "PartyId",
                principalTable: "Parties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Signatures_Users_SignedByUserId",
                table: "Signatures",
                column: "SignedByUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Parties_PartyId",
                table: "Users",
                column: "PartyId",
                principalTable: "Parties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Tenants_TenantId",
                table: "Users",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Approvals_Contracts_ContractId",
                table: "Approvals");

            migrationBuilder.DropForeignKey(
                name: "FK_Approvals_Parties_DecidedByPartyId",
                table: "Approvals");

            migrationBuilder.DropForeignKey(
                name: "FK_Approvals_Users_DecidedByUserId",
                table: "Approvals");

            migrationBuilder.DropForeignKey(
                name: "FK_AuditLogs_Contracts_ContractId",
                table: "AuditLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_AuditLogs_Tenants_TenantId",
                table: "AuditLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_AuditLogs_Users_UserId",
                table: "AuditLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_ContractRequestAttachments_Parties_UploadedByPartyId",
                table: "ContractRequestAttachments");

            migrationBuilder.DropForeignKey(
                name: "FK_ContractRequestAttachments_Users_UploadedByUserId",
                table: "ContractRequestAttachments");

            migrationBuilder.DropForeignKey(
                name: "FK_ContractRequestComments_Parties_PartyId",
                table: "ContractRequestComments");

            migrationBuilder.DropForeignKey(
                name: "FK_ContractRequestComments_Users_UserId",
                table: "ContractRequestComments");

            migrationBuilder.DropForeignKey(
                name: "FK_ContractRequestFieldValues_ContractTemplateFields_FieldId",
                table: "ContractRequestFieldValues");

            migrationBuilder.DropForeignKey(
                name: "FK_ContractRequests_ContractTemplateVersions_TemplateVersionId",
                table: "ContractRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_ContractRequests_ContractTemplates_TemplateId",
                table: "ContractRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_ContractRequests_Contracts_ResultingContractId",
                table: "ContractRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_ContractRequests_Parties_RequesterPartyId",
                table: "ContractRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_ContractRequests_Parties_TargetPartyId",
                table: "ContractRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_ContractRequests_Tenants_TenantId",
                table: "ContractRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_ContractRequests_Users_CreatedByUserId",
                table: "ContractRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_Contracts_ContractRequests_ContractRequestId",
                table: "Contracts");

            migrationBuilder.DropForeignKey(
                name: "FK_Contracts_ContractTemplateVersions_TemplateVersionId",
                table: "Contracts");

            migrationBuilder.DropForeignKey(
                name: "FK_Contracts_ContractTemplates_TemplateId",
                table: "Contracts");

            migrationBuilder.DropForeignKey(
                name: "FK_Contracts_Parties_RequesterPartyId",
                table: "Contracts");

            migrationBuilder.DropForeignKey(
                name: "FK_Contracts_Parties_TargetPartyId",
                table: "Contracts");

            migrationBuilder.DropForeignKey(
                name: "FK_Contracts_Tenants_TenantId",
                table: "Contracts");

            migrationBuilder.DropForeignKey(
                name: "FK_ContractTemplates_ContractTemplateVersions_CurrentDraftVersionId",
                table: "ContractTemplates");

            migrationBuilder.DropForeignKey(
                name: "FK_ContractTemplates_ContractTemplateVersions_CurrentPublishedVersionId",
                table: "ContractTemplates");

            migrationBuilder.DropForeignKey(
                name: "FK_ContractTemplates_Parties_OwnerPartyId",
                table: "ContractTemplates");

            migrationBuilder.DropForeignKey(
                name: "FK_ContractTemplates_Tenants_TenantId",
                table: "ContractTemplates");

            migrationBuilder.DropForeignKey(
                name: "FK_ContractTemplateVersions_Users_CreatedByUserId",
                table: "ContractTemplateVersions");

            migrationBuilder.DropForeignKey(
                name: "FK_ContractVersions_Parties_CreatedByPartyId",
                table: "ContractVersions");

            migrationBuilder.DropForeignKey(
                name: "FK_ContractVersions_Users_CreatedByUserId",
                table: "ContractVersions");

            migrationBuilder.DropForeignKey(
                name: "FK_Documents_ContractVersions_ContractVersionId",
                table: "Documents");

            migrationBuilder.DropForeignKey(
                name: "FK_Parties_Tenants_TenantId",
                table: "Parties");

            migrationBuilder.DropForeignKey(
                name: "FK_Signatures_Parties_PartyId",
                table: "Signatures");

            migrationBuilder.DropForeignKey(
                name: "FK_Signatures_Users_SignedByUserId",
                table: "Signatures");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Parties_PartyId",
                table: "Users");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Tenants_TenantId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_PartyId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_TenantId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Signatures_PartyId",
                table: "Signatures");

            migrationBuilder.DropIndex(
                name: "IX_Signatures_SignedByUserId",
                table: "Signatures");

            migrationBuilder.DropIndex(
                name: "IX_Documents_ContractVersionId",
                table: "Documents");

            migrationBuilder.DropIndex(
                name: "IX_ContractVersions_CreatedByPartyId",
                table: "ContractVersions");

            migrationBuilder.DropIndex(
                name: "IX_ContractVersions_CreatedByUserId",
                table: "ContractVersions");

            migrationBuilder.DropIndex(
                name: "IX_ContractTemplateVersions_CreatedByUserId",
                table: "ContractTemplateVersions");

            migrationBuilder.DropIndex(
                name: "IX_ContractTemplates_CurrentDraftVersionId",
                table: "ContractTemplates");

            migrationBuilder.DropIndex(
                name: "IX_ContractTemplates_CurrentPublishedVersionId",
                table: "ContractTemplates");

            migrationBuilder.DropIndex(
                name: "IX_ContractTemplates_OwnerPartyId",
                table: "ContractTemplates");

            migrationBuilder.DropIndex(
                name: "IX_Contracts_ContractRequestId",
                table: "Contracts");

            migrationBuilder.DropIndex(
                name: "IX_Contracts_RequesterPartyId",
                table: "Contracts");

            migrationBuilder.DropIndex(
                name: "IX_Contracts_TargetPartyId",
                table: "Contracts");

            migrationBuilder.DropIndex(
                name: "IX_Contracts_TemplateId",
                table: "Contracts");

            migrationBuilder.DropIndex(
                name: "IX_Contracts_TemplateVersionId",
                table: "Contracts");

            migrationBuilder.DropIndex(
                name: "IX_ContractRequests_CreatedByUserId",
                table: "ContractRequests");

            migrationBuilder.DropIndex(
                name: "IX_ContractRequests_RequesterPartyId",
                table: "ContractRequests");

            migrationBuilder.DropIndex(
                name: "IX_ContractRequests_ResultingContractId",
                table: "ContractRequests");

            migrationBuilder.DropIndex(
                name: "IX_ContractRequests_TargetPartyId",
                table: "ContractRequests");

            migrationBuilder.DropIndex(
                name: "IX_ContractRequests_TemplateId",
                table: "ContractRequests");

            migrationBuilder.DropIndex(
                name: "IX_ContractRequestFieldValues_FieldId",
                table: "ContractRequestFieldValues");

            migrationBuilder.DropIndex(
                name: "IX_ContractRequestComments_PartyId",
                table: "ContractRequestComments");

            migrationBuilder.DropIndex(
                name: "IX_ContractRequestComments_UserId",
                table: "ContractRequestComments");

            migrationBuilder.DropIndex(
                name: "IX_ContractRequestAttachments_UploadedByPartyId",
                table: "ContractRequestAttachments");

            migrationBuilder.DropIndex(
                name: "IX_ContractRequestAttachments_UploadedByUserId",
                table: "ContractRequestAttachments");

            migrationBuilder.DropIndex(
                name: "IX_AuditLogs_ContractId",
                table: "AuditLogs");

            migrationBuilder.DropIndex(
                name: "IX_AuditLogs_UserId",
                table: "AuditLogs");

            migrationBuilder.DropIndex(
                name: "IX_Approvals_ContractId",
                table: "Approvals");

            migrationBuilder.DropIndex(
                name: "IX_Approvals_DecidedByPartyId",
                table: "Approvals");

            migrationBuilder.DropIndex(
                name: "IX_Approvals_DecidedByUserId",
                table: "Approvals");

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                table: "Signatures",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                table: "Documents",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                table: "ContractVersions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedByUserId",
                table: "ContractTemplateVersions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                table: "ContractTemplateVersions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                table: "ContractTemplateSteps",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                table: "ContractTemplateFields",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                table: "ContractRequestFieldValues",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                table: "ContractRequestComments",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                table: "ContractRequestAttachments",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                table: "Approvals",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));
        }
    }
}
