using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContractPlatform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UserHasOnePartyDropBusinessTenantId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContractRequests_Tenants_TenantId",
                table: "ContractRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_Contracts_Tenants_TenantId",
                table: "Contracts");

            migrationBuilder.DropForeignKey(
                name: "FK_ContractTemplates_Tenants_TenantId",
                table: "ContractTemplates");

            migrationBuilder.DropForeignKey(
                name: "FK_Parties_Tenants_TenantId",
                table: "Parties");

            migrationBuilder.DropIndex(
                name: "IX_Parties_TenantId_Name",
                table: "Parties");

            migrationBuilder.DropIndex(
                name: "IX_Parties_UserId",
                table: "Parties");

            migrationBuilder.DropIndex(
                name: "IX_ContractTemplates_TenantId_Scope_OwnerPartyId_PartyTypeId_Status",
                table: "ContractTemplates");

            migrationBuilder.DropIndex(
                name: "IX_Contracts_TenantId_ContractNumber",
                table: "Contracts");

            migrationBuilder.DropIndex(
                name: "IX_ContractRequests_TenantId_Status_CreatedAt",
                table: "ContractRequests");

            migrationBuilder.Sql("""
                DECLARE @now datetime2 = SYSUTCDATETIME();
                DECLARE @otherTypeId int = (SELECT TOP (1) [Id] FROM [PartyTypes] WHERE [Code] = N'OTHER_ORGANIZATION');
                IF @otherTypeId IS NULL
                    THROW 50001, 'Party type OTHER_ORGANIZATION is required before User 1:1 Party migration.', 1;

                SELECT
                    p.[Id] AS [PartyId],
                    NEWID() AS [UserId],
                    p.[TenantId],
                    p.[Name]
                INTO #OrphanParties
                FROM [Parties] AS p
                WHERE p.[UserId] IS NULL;

                INSERT INTO [Users] ([Id], [TenantId], [Email], [PasswordHash], [DisplayName], [Role], [IsActive], [LegalType], [CreatedAt])
                SELECT
                    o.[UserId],
                    o.[TenantId],
                    N'migrated-party-' + LOWER(REPLACE(CONVERT(nvarchar(36), o.[PartyId]), N'-', N'')) + N'@local',
                    N'MIGRATED-NO-LOGIN',
                    LEFT(o.[Name], 200),
                    2,
                    0,
                    2,
                    @now
                FROM #OrphanParties AS o;

                UPDATE p
                SET p.[UserId] = o.[UserId]
                FROM [Parties] AS p
                INNER JOIN #OrphanParties AS o ON o.[PartyId] = p.[Id];

                SELECT
                    x.[Id] AS [PartyId],
                    x.[UserId] AS [OldUserId],
                    x.[TenantId],
                    x.[Name],
                    NEWID() AS [NewUserId]
                INTO #ExtraParties
                FROM (
                    SELECT
                        p.[Id],
                        p.[UserId],
                        p.[TenantId],
                        p.[Name],
                        ROW_NUMBER() OVER (PARTITION BY p.[UserId] ORDER BY p.[CreatedAt], p.[Id]) AS [rn]
                    FROM [Parties] AS p
                    WHERE p.[UserId] IS NOT NULL
                ) AS x
                WHERE x.[rn] > 1;

                INSERT INTO [Users] ([Id], [TenantId], [Email], [PasswordHash], [DisplayName], [Role], [IsActive], [LegalType], [CreatedAt])
                SELECT
                    e.[NewUserId],
                    e.[TenantId],
                    N'migrated-party-' + LOWER(REPLACE(CONVERT(nvarchar(36), e.[PartyId]), N'-', N'')) + N'@local',
                    N'MIGRATED-NO-LOGIN',
                    LEFT(e.[Name], 200),
                    2,
                    0,
                    2,
                    @now
                FROM #ExtraParties AS e;

                UPDATE p
                SET p.[UserId] = e.[NewUserId]
                FROM [Parties] AS p
                INNER JOIN #ExtraParties AS e ON e.[PartyId] = p.[Id];

                INSERT INTO [Parties] ([Id], [UserId], [Name], [PartyTypeId], [TenantId], [Email], [IsActive], [CreatedAt])
                SELECT
                    NEWID(),
                    u.[Id],
                    LEFT(u.[DisplayName], 200),
                    @otherTypeId,
                    u.[TenantId],
                    u.[Email],
                    1,
                    @now
                FROM [Users] AS u
                WHERE NOT EXISTS (SELECT 1 FROM [Parties] AS p WHERE p.[UserId] = u.[Id]);

                UPDATE c
                SET c.[PartyId] = p.[Id]
                FROM [ContractRequestComments] AS c
                INNER JOIN [Parties] AS p ON p.[UserId] = c.[UserId]
                WHERE c.[PartyId] IS NULL;

                UPDATE c
                SET c.[PartyId] = r.[RequesterPartyId]
                FROM [ContractRequestComments] AS c
                INNER JOIN [ContractRequests] AS r ON r.[Id] = c.[ContractRequestId]
                WHERE c.[PartyId] IS NULL;

                UPDATE a
                SET a.[UploadedByPartyId] = p.[Id]
                FROM [ContractRequestAttachments] AS a
                INNER JOIN [Parties] AS p ON p.[UserId] = a.[UploadedByUserId]
                WHERE a.[UploadedByPartyId] IS NULL;

                UPDATE a
                SET a.[UploadedByPartyId] = r.[RequesterPartyId]
                FROM [ContractRequestAttachments] AS a
                INNER JOIN [ContractRequests] AS r ON r.[Id] = a.[ContractRequestId]
                WHERE a.[UploadedByPartyId] IS NULL;

                UPDATE t
                SET t.[OwnerPartyId] = admin.[PartyId]
                FROM [ContractTemplates] AS t
                INNER JOIN (
                    SELECT u.[TenantId], MIN(p.[Id]) AS [PartyId]
                    FROM [Users] AS u
                    INNER JOIN [Parties] AS p ON p.[UserId] = u.[Id]
                    WHERE u.[Role] = 1
                    GROUP BY u.[TenantId]
                ) AS admin ON admin.[TenantId] = t.[TenantId]
                WHERE t.[OwnerPartyId] IS NULL;

                UPDATE t
                SET t.[OwnerPartyId] = anyp.[PartyId]
                FROM [ContractTemplates] AS t
                INNER JOIN (
                    SELECT [TenantId], MIN([Id]) AS [PartyId]
                    FROM [Parties]
                    GROUP BY [TenantId]
                ) AS anyp ON anyp.[TenantId] = t.[TenantId]
                WHERE t.[OwnerPartyId] IS NULL;

                DROP TABLE #OrphanParties;
                DROP TABLE #ExtraParties;
                """);

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "Parties");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "ContractTemplates");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "Contracts");

            migrationBuilder.DropColumn(
                name: "TenantId",
                table: "ContractRequests");

            migrationBuilder.AlterColumn<Guid>(
                name: "UserId",
                table: "Parties",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "OwnerPartyId",
                table: "ContractTemplates",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "PartyId",
                table: "ContractRequestComments",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "UploadedByPartyId",
                table: "ContractRequestAttachments",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Parties_Name",
                table: "Parties",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Parties_UserId",
                table: "Parties",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContractTemplates_Scope_OwnerPartyId_PartyTypeId_Status",
                table: "ContractTemplates",
                columns: new[] { "Scope", "OwnerPartyId", "PartyTypeId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_ContractNumber",
                table: "Contracts",
                column: "ContractNumber");

            migrationBuilder.CreateIndex(
                name: "IX_ContractRequests_Status_CreatedAt",
                table: "ContractRequests",
                columns: new[] { "Status", "CreatedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Parties_Name",
                table: "Parties");

            migrationBuilder.DropIndex(
                name: "IX_Parties_UserId",
                table: "Parties");

            migrationBuilder.DropIndex(
                name: "IX_ContractTemplates_Scope_OwnerPartyId_PartyTypeId_Status",
                table: "ContractTemplates");

            migrationBuilder.DropIndex(
                name: "IX_Contracts_ContractNumber",
                table: "Contracts");

            migrationBuilder.DropIndex(
                name: "IX_ContractRequests_Status_CreatedAt",
                table: "ContractRequests");

            migrationBuilder.AlterColumn<Guid>(
                name: "UserId",
                table: "Parties",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                table: "Parties",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<Guid>(
                name: "OwnerPartyId",
                table: "ContractTemplates",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                table: "ContractTemplates",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                table: "Contracts",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                table: "ContractRequests",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<Guid>(
                name: "PartyId",
                table: "ContractRequestComments",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "UploadedByPartyId",
                table: "ContractRequestAttachments",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.Sql("""
                UPDATE p
                SET p.[TenantId] = u.[TenantId]
                FROM [Parties] AS p
                INNER JOIN [Users] AS u ON u.[Id] = p.[UserId];

                UPDATE t
                SET t.[TenantId] = u.[TenantId]
                FROM [ContractTemplates] AS t
                INNER JOIN [Parties] AS p ON p.[Id] = t.[OwnerPartyId]
                INNER JOIN [Users] AS u ON u.[Id] = p.[UserId];

                UPDATE r
                SET r.[TenantId] = u.[TenantId]
                FROM [ContractRequests] AS r
                INNER JOIN [Parties] AS p ON p.[Id] = r.[RequesterPartyId]
                INNER JOIN [Users] AS u ON u.[Id] = p.[UserId];

                UPDATE c
                SET c.[TenantId] = u.[TenantId]
                FROM [Contracts] AS c
                INNER JOIN [Parties] AS p ON p.[Id] = c.[RequesterPartyId]
                INNER JOIN [Users] AS u ON u.[Id] = p.[UserId];
                """);

            migrationBuilder.CreateIndex(
                name: "IX_Parties_TenantId_Name",
                table: "Parties",
                columns: new[] { "TenantId", "Name" });

            migrationBuilder.CreateIndex(
                name: "IX_Parties_UserId",
                table: "Parties",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractTemplates_TenantId_Scope_OwnerPartyId_PartyTypeId_Status",
                table: "ContractTemplates",
                columns: new[] { "TenantId", "Scope", "OwnerPartyId", "PartyTypeId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_TenantId_ContractNumber",
                table: "Contracts",
                columns: new[] { "TenantId", "ContractNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContractRequests_TenantId_Status_CreatedAt",
                table: "ContractRequests",
                columns: new[] { "TenantId", "Status", "CreatedAt" });

            migrationBuilder.AddForeignKey(
                name: "FK_ContractRequests_Tenants_TenantId",
                table: "ContractRequests",
                column: "TenantId",
                principalTable: "Tenants",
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
                name: "FK_ContractTemplates_Tenants_TenantId",
                table: "ContractTemplates",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Parties_Tenants_TenantId",
                table: "Parties",
                column: "TenantId",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
