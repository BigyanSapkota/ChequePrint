using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CheckLayoutData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CheckLayoutData",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    BankName = table.Column<string>(type: "text", nullable: false),
                    BankCode = table.Column<string>(type: "text", nullable: false),
                    NameX = table.Column<double>(type: "double precision", nullable: false),
                    NameY = table.Column<double>(type: "double precision", nullable: false),
                    AmountX = table.Column<double>(type: "double precision", nullable: false),
                    AmountY = table.Column<double>(type: "double precision", nullable: false),
                    AmountInWordX = table.Column<double>(type: "double precision", nullable: false),
                    AmountInWordY = table.Column<double>(type: "double precision", nullable: false),
                    DateX = table.Column<double>(type: "double precision", nullable: false),
                    DateY = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CheckLayoutData", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CheckLayoutData");
        }
    }
}
