using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContractPlatform.Infrastructure.Persistence.Migrations
{
    /// <summary>
    /// Moves the contract type onto PartyTypeContractRule and links each ContractRequest to its rule.
    /// ContractTemplates.ContractType is dropped (it never filtered anything: one type existed).
    /// Requests whose party-type pair has no rule anymore get that rule re-created, so the FK can be required.
    /// </summary>
    public partial class ContractTypeOnPartyTypeContractRule : Migration
    {
        // Normalizes the old request value; the Persian display text was accepted as an alias.
        private const string CanonicalRequestType =
            "CASE WHEN LTRIM(RTRIM(cr.[ContractType])) IN (N'', N'قرارداد بیمه درمانی') " +
            "THEN N'HealthcareInsurance' ELSE LTRIM(RTRIM(cr.[ContractType])) END";

        // Each request's tenant and party-type pair.
        private const string RequestPairJoins = """
            JOIN [Parties] rp ON rp.[Id] = cr.[RequesterPartyId]
            JOIN [Users] ru ON ru.[Id] = rp.[UserId]
            JOIN [Parties] tp ON tp.[Id] = cr.[TargetPartyId]
            """;

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Every existing rule was used for healthcare-insurance contracts.
            migrationBuilder.AddColumn<string>(
                name: "ContractType",
                table: "PartyTypeContractRules",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "HealthcareInsurance");

            migrationBuilder.AddColumn<int>(
                name: "PartyTypeContractRuleId",
                table: "ContractRequests",
                type: "int",
                nullable: true);

            // Re-create rules that were deleted after requests were made for that pair.
            migrationBuilder.Sql($"""
                INSERT INTO [PartyTypeContractRules] ([TenantId], [FromPartyTypeId], [ToPartyTypeId], [ContractType], [CreatedAt])
                SELECT ru.[TenantId], rp.[PartyTypeId], tp.[PartyTypeId], MIN({CanonicalRequestType}), SYSUTCDATETIME()
                FROM [ContractRequests] cr
                {RequestPairJoins}
                WHERE NOT EXISTS (
                    SELECT 1 FROM [PartyTypeContractRules] r
                    WHERE r.[TenantId] = ru.[TenantId]
                      AND r.[FromPartyTypeId] = rp.[PartyTypeId]
                      AND r.[ToPartyTypeId] = tp.[PartyTypeId])
                GROUP BY ru.[TenantId], rp.[PartyTypeId], tp.[PartyTypeId];
                """);

            migrationBuilder.Sql($"""
                UPDATE cr SET cr.[PartyTypeContractRuleId] = r.[Id]
                FROM [ContractRequests] cr
                {RequestPairJoins}
                JOIN [PartyTypeContractRules] r
                    ON r.[TenantId] = ru.[TenantId]
                   AND r.[FromPartyTypeId] = rp.[PartyTypeId]
                   AND r.[ToPartyTypeId] = tp.[PartyTypeId];
                """);

            migrationBuilder.AlterColumn<int>(
                name: "PartyTypeContractRuleId",
                table: "ContractRequests",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.DropColumn(
                name: "ContractType",
                table: "ContractRequests");

            migrationBuilder.DropColumn(
                name: "ContractType",
                table: "ContractTemplates");

            migrationBuilder.CreateIndex(
                name: "IX_ContractRequests_PartyTypeContractRuleId",
                table: "ContractRequests",
                column: "PartyTypeContractRuleId");

            migrationBuilder.AddForeignKey(
                name: "FK_ContractRequests_PartyTypeContractRules_PartyTypeContractRuleId",
                table: "ContractRequests",
                column: "PartyTypeContractRuleId",
                principalTable: "PartyTypeContractRules",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        /// <remarks>Rules re-created by Up are kept.</remarks>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContractRequests_PartyTypeContractRules_PartyTypeContractRuleId",
                table: "ContractRequests");

            migrationBuilder.DropIndex(
                name: "IX_ContractRequests_PartyTypeContractRuleId",
                table: "ContractRequests");

            migrationBuilder.AddColumn<string>(
                name: "ContractType",
                table: "ContractRequests",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql("""
                UPDATE cr SET cr.[ContractType] = r.[ContractType]
                FROM [ContractRequests] cr
                JOIN [PartyTypeContractRules] r ON r.[Id] = cr.[PartyTypeContractRuleId];
                """);

            migrationBuilder.AddColumn<string>(
                name: "ContractType",
                table: "ContractTemplates",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "HealthcareInsurance");

            migrationBuilder.DropColumn(
                name: "PartyTypeContractRuleId",
                table: "ContractRequests");

            migrationBuilder.DropColumn(
                name: "ContractType",
                table: "PartyTypeContractRules");
        }
    }
}
