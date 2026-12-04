using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContractPlatform.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddContractPayments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BaleWalletId",
                table: "Parties",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ContractPayments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContractId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayerPartyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PayeePartyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AmountRial = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    InvoicePayload = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    InvoiceLink = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    PayeeWalletId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    BaleChargeId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ProviderChargeId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    PaidAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SettledAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContractPayments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContractPayments_Contracts_ContractId",
                        column: x => x.ContractId,
                        principalTable: "Contracts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ContractPayments_Parties_PayeePartyId",
                        column: x => x.PayeePartyId,
                        principalTable: "Parties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ContractPayments_Parties_PayerPartyId",
                        column: x => x.PayerPartyId,
                        principalTable: "Parties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ContractPayments_BaleChargeId",
                table: "ContractPayments",
                column: "BaleChargeId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractPayments_ContractId",
                table: "ContractPayments",
                column: "ContractId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractPayments_InvoicePayload",
                table: "ContractPayments",
                column: "InvoicePayload",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContractPayments_PayeePartyId",
                table: "ContractPayments",
                column: "PayeePartyId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractPayments_PayerPartyId",
                table: "ContractPayments",
                column: "PayerPartyId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContractPayments");

            migrationBuilder.DropColumn(
                name: "BaleWalletId",
                table: "Parties");
        }
    }
}
