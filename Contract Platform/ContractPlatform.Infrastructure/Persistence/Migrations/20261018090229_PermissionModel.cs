using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContractPlatform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class PermissionModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "PasswordSetupPending",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "PermissionsVersion",
                table: "Users",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "GrantedByUserId",
                table: "UserPermissions",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserPermissions_GrantedByUserId",
                table: "UserPermissions",
                column: "GrantedByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserPermissions_Users_GrantedByUserId",
                table: "UserPermissions",
                column: "GrantedByUserId",
                principalTable: "Users",
                principalColumn: "Id");

            // Data below is frozen on purpose: a migration must not follow later catalog edits.
            // Kept in sync with Domain/PermissionCatalog.cs and Domain/TransitionalPermissions.cs as of this
            // migration; DbSeeder keeps the names current afterwards. Nothing enforces these codes yet.

            // 1. The permission catalog.
            migrationBuilder.Sql(@"
INSERT INTO [Permissions] ([Code], [Name], [CreatedAt])
SELECT v.[Code], v.[Name], SYSUTCDATETIME()
FROM (VALUES
    (N'System.Tenants.View', N'مشاهده سازمان‌ها'),
    (N'System.Tenants.Manage', N'مدیریت سازمان‌ها'),
    (N'System.PartyTypes.View', N'مشاهده نوع‌های طرف قرارداد سازمان‌ها'),
    (N'System.PartyTypes.Manage', N'مدیریت نوع‌های طرف قرارداد سازمان‌ها'),
    (N'System.ContractRules.View', N'مشاهده قواعد قرارداد'),
    (N'System.ContractRules.Manage', N'مدیریت قواعد قرارداد'),
    (N'System.ContractRequests.View', N'مشاهده درخواست‌های قرارداد همه سازمان‌ها'),
    (N'System.Users.View', N'مشاهده کاربران همه سازمان‌ها'),
    (N'System.Users.Manage', N'مدیریت کاربران همه سازمان‌ها'),
    (N'Users.View', N'مشاهده کاربران'),
    (N'Users.Create', N'ایجاد کاربر'),
    (N'Users.Update', N'ویرایش کاربر'),
    (N'Users.ManageStatus', N'فعال و غیرفعال‌سازی کاربر'),
    (N'Users.ManagePermissions', N'مدیریت دسترسی کاربران'),
    (N'Parties.View', N'مشاهده طرف‌های قرارداد'),
    (N'Parties.Create', N'ایجاد طرف قرارداد'),
    (N'Parties.Update', N'ویرایش طرف قرارداد'),
    (N'PartyProfile.ManageWallet', N'مدیریت کیف‌پول بله طرف خود'),
    (N'PartyTypes.View', N'مشاهده همه نوع‌های طرف قرارداد'),
    (N'Templates.View', N'مشاهده قالب‌ها'),
    (N'Templates.Create', N'ایجاد قالب'),
    (N'Templates.Update', N'ویرایش قالب'),
    (N'Templates.Publish', N'انتشار و فعال‌سازی قالب'),
    (N'Templates.Archive', N'بایگانی قالب'),
    (N'Templates.ManageGlobal', N'مدیریت قالب‌های سراسری'),
    (N'ContractRequests.View', N'مشاهده درخواست‌های قرارداد'),
    (N'ContractRequests.ViewAll', N'مشاهده همه درخواست‌های قرارداد سازمان'),
    (N'ContractRequests.Create', N'ایجاد و ارسال درخواست قرارداد'),
    (N'ContractRequests.ManageContent', N'تکمیل قرارداد توسط متقاضی'),
    (N'ContractRequests.Review', N'بررسی، تأیید و رد درخواست قرارداد'),
    (N'ContractRequests.Collaborate', N'یادداشت و پیوست درخواست قرارداد'),
    (N'Contracts.View', N'مشاهده قراردادها'),
    (N'Contracts.ViewAll', N'مشاهده همه قراردادهای سازمان'),
    (N'Contracts.ViewContent', N'مشاهده متن قرارداد طرف‌های دیگر'),
    (N'Contracts.Negotiate', N'ثبت و پذیرش نسخه قرارداد'),
    (N'Contracts.Sign', N'امضای قرارداد'),
    (N'Contracts.Collaborate', N'یادداشت و پیوست قرارداد'),
    (N'Payments.View', N'مشاهده پرداخت'),
    (N'Payments.Issue', N'صدور صورتحساب'),
    (N'Payments.Pay', N'پرداخت صورتحساب')
) AS v([Code], [Name])
WHERE NOT EXISTS (SELECT 1 FROM [Permissions] p WHERE p.[Code] = v.[Code]);
");

            // 2. Role bundles. Role: 1 TenantAdmin (A), 2 Operator / 3 Reviewer / 4 Signer (P), 5 SuperAdmin (S).
            migrationBuilder.Sql(@"
INSERT INTO [UserPermissions] ([Id], [UserId], [PermissionId], [CreatedAt])
SELECT NEWID(), u.[Id], p.[Id], SYSUTCDATETIME()
FROM [Users] u
JOIN (VALUES
    (N'S', N'System.Tenants.View'),
    (N'S', N'System.Tenants.Manage'),
    (N'S', N'System.PartyTypes.View'),
    (N'S', N'System.PartyTypes.Manage'),
    (N'S', N'System.ContractRules.View'),
    (N'S', N'System.ContractRules.Manage'),
    (N'S', N'System.ContractRequests.View'),
    (N'S', N'System.Users.View'),
    (N'S', N'System.Users.Manage'),
    (N'A', N'Users.View'),
    (N'A', N'Users.Create'),
    (N'A', N'Users.Update'),
    (N'A', N'Users.ManageStatus'),
    (N'A', N'Users.ManagePermissions'),
    (N'A', N'Parties.View'),
    (N'A', N'Parties.Update'),
    (N'A', N'PartyTypes.View'),
    (N'A', N'ContractRequests.View'),
    (N'A', N'ContractRequests.ViewAll'),
    (N'A', N'Contracts.View'),
    (N'A', N'Contracts.ViewAll'),
    (N'A', N'Contracts.ViewContent'),
    (N'A', N'Payments.View'),
    (N'A', N'Templates.View'),
    (N'A', N'Templates.Create'),
    (N'A', N'Templates.Update'),
    (N'A', N'Templates.Publish'),
    (N'A', N'Templates.Archive'),
    (N'A', N'Templates.ManageGlobal'),
    (N'P', N'Parties.View'),
    (N'P', N'PartyProfile.ManageWallet'),
    (N'P', N'ContractRequests.View'),
    (N'P', N'ContractRequests.Create'),
    (N'P', N'ContractRequests.Review'),
    (N'P', N'ContractRequests.Collaborate'),
    (N'P', N'Contracts.View'),
    (N'P', N'Contracts.Negotiate'),
    (N'P', N'Contracts.Sign'),
    (N'P', N'Contracts.Collaborate'),
    (N'P', N'Payments.View'),
    (N'P', N'Payments.Issue'),
    (N'P', N'Payments.Pay')
) AS b([Bundle], [Code])
    ON b.[Bundle] = CASE u.[Role] WHEN 5 THEN N'S' WHEN 1 THEN N'A' ELSE N'P' END
JOIN [Permissions] p ON p.[Code] = b.[Code]
WHERE NOT EXISTS (SELECT 1 FROM [UserPermissions] up WHERE up.[UserId] = u.[Id] AND up.[PermissionId] = p.[Id]);
");

            // 3. Codes the legacy permissions map to. Not for SuperAdmin (party-less); a TenantAdmin gets no
            // Parties.Create because it cannot send CreatePartyCommand today.
            migrationBuilder.Sql(@"
INSERT INTO [UserPermissions] ([Id], [UserId], [PermissionId], [CreatedAt])
SELECT NEWID(), x.[UserId], x.[PermissionId], SYSUTCDATETIME()
FROM (
    SELECT DISTINCT up.[UserId], p.[Id] AS [PermissionId]
    FROM [UserPermissions] up
    JOIN [Users] u ON u.[Id] = up.[UserId]
    JOIN [Permissions] lp ON lp.[Id] = up.[PermissionId]
    JOIN (VALUES
        (N'TEMPLATE_MANAGEMENT', N'Templates.View'),
        (N'TEMPLATE_MANAGEMENT', N'Templates.Create'),
        (N'TEMPLATE_MANAGEMENT', N'Templates.Update'),
        (N'TEMPLATE_MANAGEMENT', N'Templates.Publish'),
        (N'TEMPLATE_MANAGEMENT', N'Templates.Archive'),
        (N'PARTY_MANAGEMENT', N'Parties.Create'),
        (N'REQUESTER_CONTRACT_MANAGEMENT', N'ContractRequests.ManageContent')
    ) AS m([Legacy], [Code]) ON m.[Legacy] = lp.[Code]
    JOIN [Permissions] p ON p.[Code] = m.[Code]
    WHERE u.[Role] <> 5 AND NOT (u.[Role] = 1 AND m.[Code] = N'Parties.Create')
) AS x
WHERE NOT EXISTS (SELECT 1 FROM [UserPermissions] up WHERE up.[UserId] = x.[UserId] AND up.[PermissionId] = x.[PermissionId]);
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Catalog codes contain a dot; the three legacy codes (TEMPLATE_MANAGEMENT, ...) do not.
            migrationBuilder.Sql(@"
DELETE up FROM [UserPermissions] up
JOIN [Permissions] p ON p.[Id] = up.[PermissionId]
WHERE p.[Code] LIKE N'%.%';

DELETE FROM [Permissions] WHERE [Code] LIKE N'%.%';
");

            migrationBuilder.DropForeignKey(
                name: "FK_UserPermissions_Users_GrantedByUserId",
                table: "UserPermissions");

            migrationBuilder.DropIndex(
                name: "IX_UserPermissions_GrantedByUserId",
                table: "UserPermissions");

            migrationBuilder.DropColumn(
                name: "PasswordSetupPending",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "PermissionsVersion",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "GrantedByUserId",
                table: "UserPermissions");
        }
    }
}
