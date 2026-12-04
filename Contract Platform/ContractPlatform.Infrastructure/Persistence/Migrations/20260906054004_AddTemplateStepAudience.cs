using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContractPlatform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTemplateStepAudience : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Audience",
                table: "ContractTemplateSteps",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.Sql("""
                UPDATE [ContractRequests]
                SET [ContractType] = N'HealthcareInsurance'
                WHERE [ContractType] = N'قرارداد بیمه درمانی';
                UPDATE [Contracts]
                SET [ContractType] = N'HealthcareInsurance'
                WHERE [ContractType] = N'قرارداد بیمه درمانی';
                UPDATE [ContractTemplates]
                SET [ContractType] = N'HealthcareInsurance'
                WHERE [ContractType] = N'قرارداد بیمه درمانی';
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Audience",
                table: "ContractTemplateSteps");
        }
    }
}
