using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CheckModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Check_BankId",
                table: "Check",
                column: "BankId");

            migrationBuilder.AddForeignKey(
                name: "FK_Check_Banks_BankId",
                table: "Check",
                column: "BankId",
                principalTable: "Banks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Check_Banks_BankId",
                table: "Check");

            migrationBuilder.DropIndex(
                name: "IX_Check_BankId",
                table: "Check");
        }
    }
}
