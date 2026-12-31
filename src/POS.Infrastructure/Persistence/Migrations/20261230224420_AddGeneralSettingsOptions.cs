using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace POS.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddGeneralSettingsOptions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CalcServiceAfterDiscount",
                table: "BusinessSettings",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "CalcTaxAfterDiscount",
                table: "BusinessSettings",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "ChooseOrderTypeFirst",
                table: "BusinessSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "CustomerReceiptLang",
                table: "BusinessSettings",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: false,
                defaultValue: "ar");

            migrationBuilder.AddColumn<int>(
                name: "DefaultKitchenPrepMinutes",
                table: "BusinessSettings",
                type: "int",
                nullable: false,
                defaultValue: 20);

            migrationBuilder.AddColumn<bool>(
                name: "DeliveryMandatoryCollection",
                table: "BusinessSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "KitchenReceiptLang",
                table: "BusinessSettings",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: false,
                defaultValue: "ar");

            migrationBuilder.AddColumn<bool>(
                name: "PricesIncludeTax",
                table: "BusinessSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "PrintOrderAfterVoid",
                table: "BusinessSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "PrintSummaryAfterClose",
                table: "BusinessSettings",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "RequireReturnReason",
                table: "BusinessSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RequireVoidReason",
                table: "BusinessSettings",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "UseSalesByBarcode",
                table: "BusinessSettings",
                type: "bit",
                nullable: false,
                defaultValue: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CalcServiceAfterDiscount",
                table: "BusinessSettings");

            migrationBuilder.DropColumn(
                name: "CalcTaxAfterDiscount",
                table: "BusinessSettings");

            migrationBuilder.DropColumn(
                name: "ChooseOrderTypeFirst",
                table: "BusinessSettings");

            migrationBuilder.DropColumn(
                name: "CustomerReceiptLang",
                table: "BusinessSettings");

            migrationBuilder.DropColumn(
                name: "DefaultKitchenPrepMinutes",
                table: "BusinessSettings");

            migrationBuilder.DropColumn(
                name: "DeliveryMandatoryCollection",
                table: "BusinessSettings");

            migrationBuilder.DropColumn(
                name: "KitchenReceiptLang",
                table: "BusinessSettings");

            migrationBuilder.DropColumn(
                name: "PricesIncludeTax",
                table: "BusinessSettings");

            migrationBuilder.DropColumn(
                name: "PrintOrderAfterVoid",
                table: "BusinessSettings");

            migrationBuilder.DropColumn(
                name: "PrintSummaryAfterClose",
                table: "BusinessSettings");

            migrationBuilder.DropColumn(
                name: "RequireReturnReason",
                table: "BusinessSettings");

            migrationBuilder.DropColumn(
                name: "RequireVoidReason",
                table: "BusinessSettings");

            migrationBuilder.DropColumn(
                name: "UseSalesByBarcode",
                table: "BusinessSettings");
        }
    }
}
