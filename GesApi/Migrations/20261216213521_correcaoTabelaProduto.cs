using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GesApi.Migrations
{
    /// <inheritdoc />
    public partial class correcaoTabelaProduto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDate",
                table: "Products",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Origin",
                table: "Donations",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "QuantityAdded",
                table: "Donations",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreateDate",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "Origin",
                table: "Donations");

            migrationBuilder.DropColumn(
                name: "QuantityAdded",
                table: "Donations");
        }
    }
}
