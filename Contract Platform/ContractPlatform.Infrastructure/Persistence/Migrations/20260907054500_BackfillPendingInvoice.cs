using ContractPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContractPlatform.Infrastructure.Persistence.Migrations
{
    [DbContext(typeof(ContractPlatformDbContext))]
    [Migration("20260907054500_BackfillPendingInvoice")]
    public partial class BackfillPendingInvoice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                UPDATE c
                SET c.Status = 12
                FROM Contracts AS c
                WHERE c.Status = 11
                  AND NOT EXISTS (
                      SELECT 1
                      FROM ContractPayments AS p
                      WHERE p.ContractId = c.Id
                        AND p.Status IN (1, 2)
                  );
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE Contracts SET Status = 11 WHERE Status = 12;");
        }
    }
}
