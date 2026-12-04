using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContractPlatform.Infrastructure.Persistence.Migrations
{
    /// <summary>
    /// Party 1:1 User → Tenant 1:N Party 1:N User (hand-written; the scaffold renamed unrelated columns).
    /// - Users.PartyId replaces Parties.UserId; Users.TenantId is dropped (tenant = Party.TenantId).
    /// - Party identity (Name, LegalType, NationalCode, NationalId, SiamCode, SepicUserId) moves from Users to Parties.
    /// - Actor columns become User-only: ContractVersions.CreatedByPartyId, ContractRequestAttachments.UploadedByPartyId
    ///   and ContractRequestComments.PartyId are dropped; comments get AuthorUserId; Contracts, ContractPayments
    ///   and ContractTemplates get CreatedByUserId.
    /// - Tenants.RowVersion (one TenantAdmin per tenant, enforced in CreateUserCommandHandler).
    /// - Pending Entity-base drift: surrogate Id/CreatedAt/UpdatedAt on UserPermissions and ContractTemplatePartyTypes,
    ///   UpdatedAt on Permissions/IdempotencyRecords, CreatedAt/UpdatedAt on OutboxMessages.
    /// Every backfill reads the old 1:1 columns, so Up runs before any party has a second user. Up aborts (and the
    /// migration transaction rolls back) when existing data does not fit those assumptions.
    /// </summary>
    public partial class PartyHasManyUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Guards: stop instead of guessing.
            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM [Parties] p LEFT JOIN [Users] u ON u.[Id] = p.[UserId] WHERE u.[Id] IS NULL)
    THROW 50001, 'PartyHasManyUsers: a party has no user.', 1;
IF EXISTS (SELECT 1 FROM [Parties] p JOIN [Users] u ON u.[Id] = p.[UserId] WHERE u.[TenantId] IS NULL OR u.[Role] = 5)
    THROW 50002, 'PartyHasManyUsers: a party belongs to a user without tenant or to a SuperAdmin.', 1;
IF EXISTS (SELECT 1 FROM [Users] u WHERE u.[Role] <> 5 AND NOT EXISTS (SELECT 1 FROM [Parties] p WHERE p.[UserId] = u.[Id]))
    THROW 50003, 'PartyHasManyUsers: a tenant user has no party.', 1;
IF EXISTS (SELECT 1 FROM [ContractVersions] v JOIN [Parties] p ON p.[UserId] = v.[CreatedByUserId] WHERE p.[Id] <> v.[CreatedByPartyId])
    THROW 50004, 'PartyHasManyUsers: a contract version was created on behalf of another party; dropping CreatedByPartyId would lose it.', 1;
IF EXISTS (SELECT 1 FROM [ContractRequestAttachments] a JOIN [Parties] p ON p.[UserId] = a.[UploadedByUserId] WHERE p.[Id] <> a.[UploadedByPartyId])
    THROW 50005, 'PartyHasManyUsers: an attachment was uploaded on behalf of another party; dropping UploadedByPartyId would lose it.', 1;
");

            // 2. New columns, nullable until backfilled.
            migrationBuilder.AddColumn<Guid>(name: "PartyId", table: "Users", type: "uniqueidentifier", nullable: true);
            migrationBuilder.AddColumn<Guid>(name: "TenantId", table: "Parties", type: "uniqueidentifier", nullable: true);
            migrationBuilder.AddColumn<string>(name: "Name", table: "Parties", type: "nvarchar(200)", maxLength: 200, nullable: true);
            migrationBuilder.AddColumn<int>(name: "LegalType", table: "Parties", type: "int", nullable: true);
            migrationBuilder.AddColumn<string>(name: "NationalCode", table: "Parties", type: "nvarchar(20)", maxLength: 20, nullable: true);
            migrationBuilder.AddColumn<string>(name: "NationalId", table: "Parties", type: "nvarchar(20)", maxLength: 20, nullable: true);
            migrationBuilder.AddColumn<string>(name: "SiamCode", table: "Parties", type: "nvarchar(50)", maxLength: 50, nullable: true);
            migrationBuilder.AddColumn<int>(name: "SepicUserId", table: "Parties", type: "int", nullable: true);
            migrationBuilder.AddColumn<Guid>(name: "AuthorUserId", table: "ContractRequestComments", type: "uniqueidentifier", nullable: true);
            migrationBuilder.AddColumn<Guid>(name: "CreatedByUserId", table: "Contracts", type: "uniqueidentifier", nullable: true);
            migrationBuilder.AddColumn<Guid>(name: "CreatedByUserId", table: "ContractPayments", type: "uniqueidentifier", nullable: true);
            migrationBuilder.AddColumn<Guid>(name: "CreatedByUserId", table: "ContractTemplates", type: "uniqueidentifier", nullable: true);
            migrationBuilder.AddColumn<byte[]>(name: "RowVersion", table: "Tenants", type: "rowversion", rowVersion: true, nullable: false);

            migrationBuilder.AddColumn<Guid>(name: "Id", table: "UserPermissions", type: "uniqueidentifier", nullable: true);
            migrationBuilder.AddColumn<DateTime>(name: "CreatedAt", table: "UserPermissions", type: "datetime2", nullable: true);
            migrationBuilder.AddColumn<DateTime>(name: "UpdatedAt", table: "UserPermissions", type: "datetime2", nullable: true);
            migrationBuilder.AddColumn<Guid>(name: "Id", table: "ContractTemplatePartyTypes", type: "uniqueidentifier", nullable: true);
            migrationBuilder.AddColumn<DateTime>(name: "CreatedAt", table: "ContractTemplatePartyTypes", type: "datetime2", nullable: true);
            migrationBuilder.AddColumn<DateTime>(name: "UpdatedAt", table: "ContractTemplatePartyTypes", type: "datetime2", nullable: true);
            migrationBuilder.AddColumn<DateTime>(name: "UpdatedAt", table: "Permissions", type: "datetime2", nullable: true);
            migrationBuilder.AddColumn<DateTime>(name: "UpdatedAt", table: "IdempotencyRecords", type: "datetime2", nullable: true);
            migrationBuilder.AddColumn<DateTime>(name: "CreatedAt", table: "OutboxMessages", type: "datetime2", nullable: true);
            migrationBuilder.AddColumn<DateTime>(name: "UpdatedAt", table: "OutboxMessages", type: "datetime2", nullable: true);

            // 3. Backfill from the 1:1 link (each party has exactly one user here).
            migrationBuilder.Sql(@"
UPDATE u SET u.[PartyId] = p.[Id]
FROM [Users] u JOIN [Parties] p ON p.[UserId] = u.[Id];

UPDATE p SET
    p.[TenantId] = u.[TenantId],
    p.[Name] = u.[DisplayName],
    p.[LegalType] = u.[LegalType],
    p.[NationalCode] = u.[NationalCode],
    p.[NationalId] = u.[NationalId],
    p.[SiamCode] = u.[SiamCode],
    p.[SepicUserId] = u.[SepicUserId]
FROM [Parties] p JOIN [Users] u ON u.[Id] = p.[UserId];

UPDATE c SET c.[AuthorUserId] = p.[UserId]
FROM [ContractRequestComments] c JOIN [Parties] p ON p.[Id] = c.[PartyId];

UPDATE c SET c.[CreatedByUserId] = (
    SELECT TOP (1) v.[CreatedByUserId] FROM [ContractVersions] v
    WHERE v.[ContractId] = c.[Id] ORDER BY v.[VersionNumber])
FROM [Contracts] c;

UPDATE t SET t.[CreatedByUserId] = (
    SELECT TOP (1) v.[CreatedByUserId] FROM [ContractTemplateVersions] v
    WHERE v.[TemplateId] = t.[Id] AND v.[CreatedByUserId] IS NOT NULL ORDER BY v.[VersionNumber])
FROM [ContractTemplates] t;

-- Invoices are issued by the payee (the table is empty today).
UPDATE pay SET pay.[CreatedByUserId] = p.[UserId]
FROM [ContractPayments] pay JOIN [Parties] p ON p.[Id] = pay.[PayeePartyId];

UPDATE [UserPermissions] SET [Id] = NEWID(), [CreatedAt] = SYSUTCDATETIME();
UPDATE [ContractTemplatePartyTypes] SET [Id] = NEWID(), [CreatedAt] = SYSUTCDATETIME();
UPDATE [OutboxMessages] SET [CreatedAt] = [OccurredAt];
");

            // 4. Tighten.
            migrationBuilder.AlterColumn<Guid>(name: "TenantId", table: "Parties", type: "uniqueidentifier", nullable: false, oldClrType: typeof(Guid), oldType: "uniqueidentifier", oldNullable: true);
            migrationBuilder.AlterColumn<string>(name: "Name", table: "Parties", type: "nvarchar(200)", maxLength: 200, nullable: false, oldClrType: typeof(string), oldType: "nvarchar(200)", oldMaxLength: 200, oldNullable: true);
            migrationBuilder.AlterColumn<int>(name: "LegalType", table: "Parties", type: "int", nullable: false, oldClrType: typeof(int), oldType: "int", oldNullable: true);
            migrationBuilder.AlterColumn<Guid>(name: "AuthorUserId", table: "ContractRequestComments", type: "uniqueidentifier", nullable: false, oldClrType: typeof(Guid), oldType: "uniqueidentifier", oldNullable: true);
            migrationBuilder.AlterColumn<Guid>(name: "CreatedByUserId", table: "Contracts", type: "uniqueidentifier", nullable: false, oldClrType: typeof(Guid), oldType: "uniqueidentifier", oldNullable: true);
            migrationBuilder.AlterColumn<Guid>(name: "CreatedByUserId", table: "ContractPayments", type: "uniqueidentifier", nullable: false, oldClrType: typeof(Guid), oldType: "uniqueidentifier", oldNullable: true);
            migrationBuilder.AlterColumn<Guid>(name: "Id", table: "UserPermissions", type: "uniqueidentifier", nullable: false, oldClrType: typeof(Guid), oldType: "uniqueidentifier", oldNullable: true);
            migrationBuilder.AlterColumn<DateTime>(name: "CreatedAt", table: "UserPermissions", type: "datetime2", nullable: false, oldClrType: typeof(DateTime), oldType: "datetime2", oldNullable: true);
            migrationBuilder.AlterColumn<Guid>(name: "Id", table: "ContractTemplatePartyTypes", type: "uniqueidentifier", nullable: false, oldClrType: typeof(Guid), oldType: "uniqueidentifier", oldNullable: true);
            migrationBuilder.AlterColumn<DateTime>(name: "CreatedAt", table: "ContractTemplatePartyTypes", type: "datetime2", nullable: false, oldClrType: typeof(DateTime), oldType: "datetime2", oldNullable: true);
            migrationBuilder.AlterColumn<DateTime>(name: "CreatedAt", table: "OutboxMessages", type: "datetime2", nullable: false, oldClrType: typeof(DateTime), oldType: "datetime2", oldNullable: true);

            // Junctions: surrogate Guid key plus a unique index on the pair.
            migrationBuilder.DropPrimaryKey(name: "PK_UserPermissions", table: "UserPermissions");
            migrationBuilder.AddPrimaryKey(name: "PK_UserPermissions", table: "UserPermissions", column: "Id");
            migrationBuilder.CreateIndex(name: "IX_UserPermissions_UserId_PermissionId", table: "UserPermissions", columns: new[] { "UserId", "PermissionId" }, unique: true);
            migrationBuilder.DropPrimaryKey(name: "PK_ContractTemplatePartyTypes", table: "ContractTemplatePartyTypes");
            migrationBuilder.AddPrimaryKey(name: "PK_ContractTemplatePartyTypes", table: "ContractTemplatePartyTypes", column: "Id");
            migrationBuilder.CreateIndex(name: "IX_ContractTemplatePartyTypes_TemplateId_PartyTypeId", table: "ContractTemplatePartyTypes", columns: new[] { "TemplateId", "PartyTypeId" }, unique: true);

            // 5. Drop the 1:1 link, the user's tenant and identity, and the actor PartyId copies.
            migrationBuilder.DropForeignKey(name: "FK_Parties_Users_UserId", table: "Parties");
            migrationBuilder.DropIndex(name: "IX_Parties_UserId", table: "Parties");
            migrationBuilder.DropColumn(name: "UserId", table: "Parties");

            migrationBuilder.DropForeignKey(name: "FK_Users_Tenants_TenantId", table: "Users");
            migrationBuilder.DropIndex(name: "UX_Users_TenantAdmin", table: "Users");
            migrationBuilder.DropIndex(name: "IX_Users_TenantId", table: "Users");
            migrationBuilder.DropIndex(name: "IX_Users_NationalCode", table: "Users");
            migrationBuilder.DropIndex(name: "IX_Users_NationalId", table: "Users");
            migrationBuilder.DropIndex(name: "IX_Users_SepicUserId", table: "Users");
            migrationBuilder.DropColumn(name: "TenantId", table: "Users");
            migrationBuilder.DropColumn(name: "LegalType", table: "Users");
            migrationBuilder.DropColumn(name: "NationalCode", table: "Users");
            migrationBuilder.DropColumn(name: "NationalId", table: "Users");
            migrationBuilder.DropColumn(name: "SiamCode", table: "Users");
            migrationBuilder.DropColumn(name: "SepicUserId", table: "Users");

            migrationBuilder.DropForeignKey(name: "FK_ContractRequestComments_Parties_PartyId", table: "ContractRequestComments");
            migrationBuilder.DropIndex(name: "IX_ContractRequestComments_PartyId", table: "ContractRequestComments");
            migrationBuilder.DropColumn(name: "PartyId", table: "ContractRequestComments");

            migrationBuilder.DropForeignKey(name: "FK_ContractVersions_Parties_CreatedByPartyId", table: "ContractVersions");
            migrationBuilder.DropIndex(name: "IX_ContractVersions_CreatedByPartyId", table: "ContractVersions");
            migrationBuilder.DropColumn(name: "CreatedByPartyId", table: "ContractVersions");

            migrationBuilder.DropForeignKey(name: "FK_ContractRequestAttachments_Parties_UploadedByPartyId", table: "ContractRequestAttachments");
            migrationBuilder.DropIndex(name: "IX_ContractRequestAttachments_UploadedByPartyId", table: "ContractRequestAttachments");
            migrationBuilder.DropColumn(name: "UploadedByPartyId", table: "ContractRequestAttachments");

            // 6. New indexes, keys and constraints.
            migrationBuilder.CreateIndex(name: "IX_Users_PartyId", table: "Users", column: "PartyId");
            migrationBuilder.CreateIndex(name: "IX_Parties_TenantId", table: "Parties", column: "TenantId");
            migrationBuilder.CreateIndex(name: "IX_Parties_NationalCode", table: "Parties", column: "NationalCode", unique: true, filter: "[NationalCode] IS NOT NULL");
            migrationBuilder.CreateIndex(name: "IX_Parties_NationalId", table: "Parties", column: "NationalId", unique: true, filter: "[NationalId] IS NOT NULL");
            migrationBuilder.CreateIndex(name: "IX_Parties_SepicUserId", table: "Parties", column: "SepicUserId", unique: true, filter: "[SepicUserId] IS NOT NULL");
            migrationBuilder.CreateIndex(name: "IX_ContractRequestComments_AuthorUserId", table: "ContractRequestComments", column: "AuthorUserId");
            migrationBuilder.CreateIndex(name: "IX_Contracts_CreatedByUserId", table: "Contracts", column: "CreatedByUserId");
            migrationBuilder.CreateIndex(name: "IX_ContractPayments_CreatedByUserId", table: "ContractPayments", column: "CreatedByUserId");
            migrationBuilder.CreateIndex(name: "IX_ContractTemplates_CreatedByUserId", table: "ContractTemplates", column: "CreatedByUserId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Users_PartyRole",
                table: "Users",
                sql: "([Role] = 5 AND [PartyId] IS NULL) OR ([Role] <> 5 AND [PartyId] IS NOT NULL)");

            migrationBuilder.AddForeignKey(name: "FK_Users_Parties_PartyId", table: "Users", column: "PartyId", principalTable: "Parties", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
            migrationBuilder.AddForeignKey(name: "FK_Parties_Tenants_TenantId", table: "Parties", column: "TenantId", principalTable: "Tenants", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
            migrationBuilder.AddForeignKey(name: "FK_ContractRequestComments_Users_AuthorUserId", table: "ContractRequestComments", column: "AuthorUserId", principalTable: "Users", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
            migrationBuilder.AddForeignKey(name: "FK_Contracts_Users_CreatedByUserId", table: "Contracts", column: "CreatedByUserId", principalTable: "Users", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
            migrationBuilder.AddForeignKey(name: "FK_ContractPayments_Users_CreatedByUserId", table: "ContractPayments", column: "CreatedByUserId", principalTable: "Users", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
            migrationBuilder.AddForeignKey(name: "FK_ContractTemplates_Users_CreatedByUserId", table: "ContractTemplates", column: "CreatedByUserId", principalTable: "Users", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        /// <remarks>
        /// Lossy once a party has a second user: Parties.UserId keeps only the party's earliest user, and the
        /// party identity is copied back to that user only. Rows created after Up keep their values otherwise.
        /// </remarks>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(name: "FK_Users_Parties_PartyId", table: "Users");
            migrationBuilder.DropForeignKey(name: "FK_Parties_Tenants_TenantId", table: "Parties");
            migrationBuilder.DropForeignKey(name: "FK_ContractRequestComments_Users_AuthorUserId", table: "ContractRequestComments");
            migrationBuilder.DropForeignKey(name: "FK_Contracts_Users_CreatedByUserId", table: "Contracts");
            migrationBuilder.DropForeignKey(name: "FK_ContractPayments_Users_CreatedByUserId", table: "ContractPayments");
            migrationBuilder.DropForeignKey(name: "FK_ContractTemplates_Users_CreatedByUserId", table: "ContractTemplates");
            migrationBuilder.DropCheckConstraint(name: "CK_Users_PartyRole", table: "Users");

            // Old columns back, nullable until refilled.
            migrationBuilder.AddColumn<Guid>(name: "UserId", table: "Parties", type: "uniqueidentifier", nullable: true);
            migrationBuilder.AddColumn<Guid>(name: "TenantId", table: "Users", type: "uniqueidentifier", nullable: true);
            migrationBuilder.AddColumn<int>(name: "LegalType", table: "Users", type: "int", nullable: false, defaultValue: 0);
            migrationBuilder.AddColumn<string>(name: "NationalCode", table: "Users", type: "nvarchar(20)", maxLength: 20, nullable: true);
            migrationBuilder.AddColumn<string>(name: "NationalId", table: "Users", type: "nvarchar(20)", maxLength: 20, nullable: true);
            migrationBuilder.AddColumn<string>(name: "SiamCode", table: "Users", type: "nvarchar(50)", maxLength: 50, nullable: true);
            migrationBuilder.AddColumn<int>(name: "SepicUserId", table: "Users", type: "int", nullable: true);
            migrationBuilder.AddColumn<Guid>(name: "PartyId", table: "ContractRequestComments", type: "uniqueidentifier", nullable: true);
            migrationBuilder.AddColumn<Guid>(name: "CreatedByPartyId", table: "ContractVersions", type: "uniqueidentifier", nullable: true);
            migrationBuilder.AddColumn<Guid>(name: "UploadedByPartyId", table: "ContractRequestAttachments", type: "uniqueidentifier", nullable: true);

            migrationBuilder.Sql(@"
UPDATE p SET p.[UserId] = (
    SELECT TOP (1) u.[Id] FROM [Users] u WHERE u.[PartyId] = p.[Id] ORDER BY u.[CreatedAt], u.[Id])
FROM [Parties] p;

UPDATE u SET u.[TenantId] = p.[TenantId]
FROM [Users] u JOIN [Parties] p ON p.[Id] = u.[PartyId];

UPDATE u SET
    u.[DisplayName] = p.[Name],
    u.[LegalType] = p.[LegalType],
    u.[NationalCode] = p.[NationalCode],
    u.[NationalId] = p.[NationalId],
    u.[SiamCode] = p.[SiamCode],
    u.[SepicUserId] = p.[SepicUserId]
FROM [Users] u JOIN [Parties] p ON p.[UserId] = u.[Id];

UPDATE c SET c.[PartyId] = u.[PartyId]
FROM [ContractRequestComments] c JOIN [Users] u ON u.[Id] = c.[AuthorUserId];

UPDATE v SET v.[CreatedByPartyId] = u.[PartyId]
FROM [ContractVersions] v JOIN [Users] u ON u.[Id] = v.[CreatedByUserId];

UPDATE a SET a.[UploadedByPartyId] = u.[PartyId]
FROM [ContractRequestAttachments] a JOIN [Users] u ON u.[Id] = a.[UploadedByUserId];
");

            migrationBuilder.AlterColumn<Guid>(name: "UserId", table: "Parties", type: "uniqueidentifier", nullable: false, oldClrType: typeof(Guid), oldType: "uniqueidentifier", oldNullable: true);
            migrationBuilder.AlterColumn<Guid>(name: "PartyId", table: "ContractRequestComments", type: "uniqueidentifier", nullable: false, oldClrType: typeof(Guid), oldType: "uniqueidentifier", oldNullable: true);
            migrationBuilder.AlterColumn<Guid>(name: "CreatedByPartyId", table: "ContractVersions", type: "uniqueidentifier", nullable: false, oldClrType: typeof(Guid), oldType: "uniqueidentifier", oldNullable: true);
            migrationBuilder.AlterColumn<Guid>(name: "UploadedByPartyId", table: "ContractRequestAttachments", type: "uniqueidentifier", nullable: false, oldClrType: typeof(Guid), oldType: "uniqueidentifier", oldNullable: true);

            migrationBuilder.DropIndex(name: "IX_Users_PartyId", table: "Users");
            migrationBuilder.DropIndex(name: "IX_Parties_TenantId", table: "Parties");
            migrationBuilder.DropIndex(name: "IX_Parties_NationalCode", table: "Parties");
            migrationBuilder.DropIndex(name: "IX_Parties_NationalId", table: "Parties");
            migrationBuilder.DropIndex(name: "IX_Parties_SepicUserId", table: "Parties");
            migrationBuilder.DropIndex(name: "IX_ContractRequestComments_AuthorUserId", table: "ContractRequestComments");
            migrationBuilder.DropIndex(name: "IX_Contracts_CreatedByUserId", table: "Contracts");
            migrationBuilder.DropIndex(name: "IX_ContractPayments_CreatedByUserId", table: "ContractPayments");
            migrationBuilder.DropIndex(name: "IX_ContractTemplates_CreatedByUserId", table: "ContractTemplates");

            migrationBuilder.DropColumn(name: "PartyId", table: "Users");
            migrationBuilder.DropColumn(name: "TenantId", table: "Parties");
            migrationBuilder.DropColumn(name: "Name", table: "Parties");
            migrationBuilder.DropColumn(name: "LegalType", table: "Parties");
            migrationBuilder.DropColumn(name: "NationalCode", table: "Parties");
            migrationBuilder.DropColumn(name: "NationalId", table: "Parties");
            migrationBuilder.DropColumn(name: "SiamCode", table: "Parties");
            migrationBuilder.DropColumn(name: "SepicUserId", table: "Parties");
            migrationBuilder.DropColumn(name: "AuthorUserId", table: "ContractRequestComments");
            migrationBuilder.DropColumn(name: "CreatedByUserId", table: "Contracts");
            migrationBuilder.DropColumn(name: "CreatedByUserId", table: "ContractPayments");
            migrationBuilder.DropColumn(name: "CreatedByUserId", table: "ContractTemplates");
            migrationBuilder.DropColumn(name: "RowVersion", table: "Tenants");

            migrationBuilder.DropIndex(name: "IX_UserPermissions_UserId_PermissionId", table: "UserPermissions");
            migrationBuilder.DropPrimaryKey(name: "PK_UserPermissions", table: "UserPermissions");
            migrationBuilder.AddPrimaryKey(name: "PK_UserPermissions", table: "UserPermissions", columns: new[] { "UserId", "PermissionId" });
            migrationBuilder.DropIndex(name: "IX_ContractTemplatePartyTypes_TemplateId_PartyTypeId", table: "ContractTemplatePartyTypes");
            migrationBuilder.DropPrimaryKey(name: "PK_ContractTemplatePartyTypes", table: "ContractTemplatePartyTypes");
            migrationBuilder.AddPrimaryKey(name: "PK_ContractTemplatePartyTypes", table: "ContractTemplatePartyTypes", columns: new[] { "TemplateId", "PartyTypeId" });
            migrationBuilder.DropColumn(name: "Id", table: "UserPermissions");
            migrationBuilder.DropColumn(name: "CreatedAt", table: "UserPermissions");
            migrationBuilder.DropColumn(name: "UpdatedAt", table: "UserPermissions");
            migrationBuilder.DropColumn(name: "Id", table: "ContractTemplatePartyTypes");
            migrationBuilder.DropColumn(name: "CreatedAt", table: "ContractTemplatePartyTypes");
            migrationBuilder.DropColumn(name: "UpdatedAt", table: "ContractTemplatePartyTypes");
            migrationBuilder.DropColumn(name: "UpdatedAt", table: "Permissions");
            migrationBuilder.DropColumn(name: "UpdatedAt", table: "IdempotencyRecords");
            migrationBuilder.DropColumn(name: "CreatedAt", table: "OutboxMessages");
            migrationBuilder.DropColumn(name: "UpdatedAt", table: "OutboxMessages");

            migrationBuilder.CreateIndex(name: "IX_Parties_UserId", table: "Parties", column: "UserId", unique: true);
            migrationBuilder.CreateIndex(name: "IX_Users_TenantId", table: "Users", column: "TenantId");
            migrationBuilder.CreateIndex(name: "UX_Users_TenantAdmin", table: "Users", column: "TenantId", unique: true, filter: "[Role] = 1 AND [TenantId] IS NOT NULL");
            migrationBuilder.CreateIndex(name: "IX_Users_NationalCode", table: "Users", column: "NationalCode", unique: true, filter: "[NationalCode] IS NOT NULL");
            migrationBuilder.CreateIndex(name: "IX_Users_NationalId", table: "Users", column: "NationalId", unique: true, filter: "[NationalId] IS NOT NULL");
            migrationBuilder.CreateIndex(name: "IX_Users_SepicUserId", table: "Users", column: "SepicUserId", unique: true, filter: "[SepicUserId] IS NOT NULL");
            migrationBuilder.CreateIndex(name: "IX_ContractRequestComments_PartyId", table: "ContractRequestComments", column: "PartyId");
            migrationBuilder.CreateIndex(name: "IX_ContractVersions_CreatedByPartyId", table: "ContractVersions", column: "CreatedByPartyId");
            migrationBuilder.CreateIndex(name: "IX_ContractRequestAttachments_UploadedByPartyId", table: "ContractRequestAttachments", column: "UploadedByPartyId");

            migrationBuilder.AddForeignKey(name: "FK_Parties_Users_UserId", table: "Parties", column: "UserId", principalTable: "Users", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
            migrationBuilder.AddForeignKey(name: "FK_Users_Tenants_TenantId", table: "Users", column: "TenantId", principalTable: "Tenants", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
            migrationBuilder.AddForeignKey(name: "FK_ContractRequestComments_Parties_PartyId", table: "ContractRequestComments", column: "PartyId", principalTable: "Parties", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
            migrationBuilder.AddForeignKey(name: "FK_ContractVersions_Parties_CreatedByPartyId", table: "ContractVersions", column: "CreatedByPartyId", principalTable: "Parties", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
            migrationBuilder.AddForeignKey(name: "FK_ContractRequestAttachments_Parties_UploadedByPartyId", table: "ContractRequestAttachments", column: "UploadedByPartyId", principalTable: "Parties", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
        }
    }
}
