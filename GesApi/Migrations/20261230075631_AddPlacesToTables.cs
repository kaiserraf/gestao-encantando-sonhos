using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GesApi.Migrations
{
    /// <inheritdoc />
    public partial class AddPlacesToTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Places",
                table: "Tables",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Places",
                table: "Tables");
        }
    }
}
