using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace POS.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ExpandBusinessSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "BusinessSettings",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "AllowNegativeStock",
                table: "BusinessSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "CurrencySymbol",
                table: "BusinessSettings",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "ج.م");

            migrationBuilder.AddColumn<string>(
                name: "InvoicePrefix",
                table: "BusinessSettings",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "INV");

            migrationBuilder.AddColumn<decimal>(
                name: "MaxDiscountPercent",
                table: "BusinessSettings",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 100m);

            migrationBuilder.AddColumn<string>(
                name: "Phone",
                table: "BusinessSettings",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TaxNumber",
                table: "BusinessSettings",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ThermalReceipt",
                table: "BusinessSettings",
                type: "bit",
                nullable: false,
                defaultValue: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address",
                table: "BusinessSettings");

            migrationBuilder.DropColumn(
                name: "AllowNegativeStock",
                table: "BusinessSettings");

            migrationBuilder.DropColumn(
                name: "CurrencySymbol",
                table: "BusinessSettings");

            migrationBuilder.DropColumn(
                name: "InvoicePrefix",
                table: "BusinessSettings");

            migrationBuilder.DropColumn(
                name: "MaxDiscountPercent",
                table: "BusinessSettings");

            migrationBuilder.DropColumn(
                name: "Phone",
                table: "BusinessSettings");

            migrationBuilder.DropColumn(
                name: "TaxNumber",
                table: "BusinessSettings");

            migrationBuilder.DropColumn(
                name: "ThermalReceipt",
                table: "BusinessSettings");
        }
    }
}
