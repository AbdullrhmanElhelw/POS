using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace POS.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPrinterSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "KickDrawer",
                table: "BusinessSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "PrintAfterSale",
                table: "BusinessSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "PrinterMode",
                table: "BusinessSettings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PrinterPaperMm",
                table: "BusinessSettings",
                type: "int",
                nullable: false,
                defaultValue: 80);

            migrationBuilder.AddColumn<bool>(
                name: "PrinterRaster",
                table: "BusinessSettings",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "PrinterTarget",
                table: "BusinessSettings",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "KickDrawer",
                table: "BusinessSettings");

            migrationBuilder.DropColumn(
                name: "PrintAfterSale",
                table: "BusinessSettings");

            migrationBuilder.DropColumn(
                name: "PrinterMode",
                table: "BusinessSettings");

            migrationBuilder.DropColumn(
                name: "PrinterPaperMm",
                table: "BusinessSettings");

            migrationBuilder.DropColumn(
                name: "PrinterRaster",
                table: "BusinessSettings");

            migrationBuilder.DropColumn(
                name: "PrinterTarget",
                table: "BusinessSettings");
        }
    }
}
