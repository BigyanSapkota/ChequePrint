using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class PayeeBankId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Bank",
                table: "Payees",
                newName: "BankId");

            migrationBuilder.CreateIndex(
                name: "IX_Payees_BankId",
                table: "Payees",
                column: "BankId");

            migrationBuilder.AddForeignKey(
                name: "FK_Payees_Banks_BankId",
                table: "Payees",
                column: "BankId",
                principalTable: "Banks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payees_Banks_BankId",
                table: "Payees");

            migrationBuilder.DropIndex(
                name: "IX_Payees_BankId",
                table: "Payees");

            migrationBuilder.RenameColumn(
                name: "BankId",
                table: "Payees",
                newName: "Bank");
        }
    }
}
