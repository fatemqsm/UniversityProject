using ContractPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContractPlatform.Infrastructure.Persistence.Migrations
{
    [DbContext(typeof(ContractPlatformDbContext))]
    [Migration("20260912110000_NormalizeTemplateFieldSourcePartyToSystem")]
    public partial class NormalizeTemplateFieldSourcePartyToSystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                UPDATE ContractTemplateFields
                SET Source = 1
                WHERE Source = 2;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                UPDATE ContractTemplateFields
                SET Source = 2
                WHERE Source = 1
                  AND [Key] IN (
                    N'RequesterName',
                    N'RequesterPhone',
                    N'RequesterEmail',
                    N'RequesterNationalId',
                    N'TargetName',
                    N'TargetPhone',
                    N'TargetEmail',
                    N'TargetNationalId'
                  );
                """);
        }
    }
}
