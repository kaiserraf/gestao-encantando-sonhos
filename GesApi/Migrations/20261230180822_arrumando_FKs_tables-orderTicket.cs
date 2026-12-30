using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GesApi.Migrations
{
    /// <inheritdoc />
    public partial class arrumando_FKs_tablesorderTicket : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tables_OrderTicket_OrderTicketId",
                table: "Tables");

            migrationBuilder.DropIndex(
                name: "IX_Tables_OrderTicketId",
                table: "Tables");

            migrationBuilder.DropColumn(
                name: "OrderTicketId",
                table: "Tables");

            migrationBuilder.AddColumn<long>(
                name: "TableId",
                table: "OrderTicket",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_OrderTicket_TableId",
                table: "OrderTicket",
                column: "TableId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderTicket_Tables_TableId",
                table: "OrderTicket",
                column: "TableId",
                principalTable: "Tables",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderTicket_Tables_TableId",
                table: "OrderTicket");

            migrationBuilder.DropIndex(
                name: "IX_OrderTicket_TableId",
                table: "OrderTicket");

            migrationBuilder.DropColumn(
                name: "TableId",
                table: "OrderTicket");

            migrationBuilder.AddColumn<long>(
                name: "OrderTicketId",
                table: "Tables",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_Tables_OrderTicketId",
                table: "Tables",
                column: "OrderTicketId");

            migrationBuilder.AddForeignKey(
                name: "FK_Tables_OrderTicket_OrderTicketId",
                table: "Tables",
                column: "OrderTicketId",
                principalTable: "OrderTicket",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
