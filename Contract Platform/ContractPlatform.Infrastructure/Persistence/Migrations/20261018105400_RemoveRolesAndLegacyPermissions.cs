using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContractPlatform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RemoveRolesAndLegacyPermissions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // The three pre-catalog codes; PermissionModel already granted their catalog equivalents.
            migrationBuilder.Sql(@"
DELETE up FROM [UserPermissions] up
JOIN [Permissions] p ON p.[Id] = up.[PermissionId]
WHERE p.[Code] IN (N'TEMPLATE_MANAGEMENT', N'PARTY_MANAGEMENT', N'REQUESTER_CONTRACT_MANAGEMENT');

DELETE FROM [Permissions]
WHERE [Code] IN (N'TEMPLATE_MANAGEMENT', N'PARTY_MANAGEMENT', N'REQUESTER_CONTRACT_MANAGEMENT');
");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Users_PartyRole",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Role",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "Tenants");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Role",
                table: "Users",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "Tenants",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            // Best-effort roles (5 = SuperAdmin for party-less users, else 2 = Operator) so the constraint
            // holds; the deleted legacy permission rows are not restored.
            migrationBuilder.Sql("UPDATE [Users] SET [Role] = CASE WHEN [PartyId] IS NULL THEN 5 ELSE 2 END;");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Users_PartyRole",
                table: "Users",
                sql: "([Role] = 5 AND [PartyId] IS NULL) OR ([Role] <> 5 AND [PartyId] IS NOT NULL)");
        }
    }
}
