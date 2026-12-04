using ContractPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContractPlatform.Infrastructure.Persistence.Migrations
{
    [DbContext(typeof(ContractPlatformDbContext))]
    [Migration("20260908110000_AddContractPaymentPayeeBotToken")]
    public partial class AddContractPaymentPayeeBotToken : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PayeeBotToken",
                table: "ContractPayments",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql(
                """
                UPDATE p
                SET PayeeBotToken = party.BaleBotToken
                FROM ContractPayments AS p
                INNER JOIN Parties AS party ON party.Id = p.PayeePartyId
                WHERE party.BaleBotToken IS NOT NULL AND party.BaleBotToken <> '';
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PayeeBotToken",
                table: "ContractPayments");
        }
    }
}
