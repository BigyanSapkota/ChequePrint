using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FontSize : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AmountFontSize",
                table: "CheckLayoutData",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AmountInWordFontSize",
                table: "CheckLayoutData",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DateFontSize",
                table: "CheckLayoutData",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MemoFontSize",
                table: "CheckLayoutData",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "MemoX",
                table: "CheckLayoutData",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "MemoY",
                table: "CheckLayoutData",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "NameFontSize",
                table: "CheckLayoutData",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AmountFontSize",
                table: "CheckLayoutData");

            migrationBuilder.DropColumn(
                name: "AmountInWordFontSize",
                table: "CheckLayoutData");

            migrationBuilder.DropColumn(
                name: "DateFontSize",
                table: "CheckLayoutData");

            migrationBuilder.DropColumn(
                name: "MemoFontSize",
                table: "CheckLayoutData");

            migrationBuilder.DropColumn(
                name: "MemoX",
                table: "CheckLayoutData");

            migrationBuilder.DropColumn(
                name: "MemoY",
                table: "CheckLayoutData");

            migrationBuilder.DropColumn(
                name: "NameFontSize",
                table: "CheckLayoutData");
        }
    }
}
