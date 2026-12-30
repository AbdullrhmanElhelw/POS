using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace POS.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDailyWorkModeAndServiceCharge : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "ServiceChargeAmount",
                table: "Sales",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ServiceChargeRate",
                table: "Sales",
                type: "decimal(9,4)",
                precision: 9,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateOnly>(
                name: "BusinessDate",
                table: "CashShifts",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "CurrentBusinessDate",
                table: "BusinessSettings",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ServiceChargeEnabled",
                table: "BusinessSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "ServiceChargePercent",
                table: "BusinessSettings",
                type: "decimal(9,4)",
                precision: 9,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "TaxEnabled",
                table: "BusinessSettings",
                type: "bit",
                nullable: false,
                defaultValue: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ServiceChargeAmount",
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "ServiceChargeRate",
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "BusinessDate",
                table: "CashShifts");

            migrationBuilder.DropColumn(
                name: "CurrentBusinessDate",
                table: "BusinessSettings");

            migrationBuilder.DropColumn(
                name: "ServiceChargeEnabled",
                table: "BusinessSettings");

            migrationBuilder.DropColumn(
                name: "ServiceChargePercent",
                table: "BusinessSettings");

            migrationBuilder.DropColumn(
                name: "TaxEnabled",
                table: "BusinessSettings");
        }
    }
}
