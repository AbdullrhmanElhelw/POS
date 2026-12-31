using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace POS.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDemoRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF OBJECT_ID(N'[DemoRequests]', N'U') IS NULL
                BEGIN
                    CREATE TABLE [DemoRequests] (
                        [Id] int NOT NULL IDENTITY,
                        [ContactName] nvarchar(120) NOT NULL,
                        [Phone] nvarchar(30) NOT NULL,
                        [BusinessName] nvarchar(150) NOT NULL,
                        [BranchCount] int NOT NULL DEFAULT 1,
                        [Notes] nvarchar(500) NULL,
                        [CreatedAtUtc] datetime2 NOT NULL,
                        [UpdatedAtUtc] datetime2 NULL,
                        CONSTRAINT [PK_DemoRequests] PRIMARY KEY ([Id])
                    );
                END
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DemoRequests");
        }
    }
}
