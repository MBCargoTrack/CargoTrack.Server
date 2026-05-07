using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CargoTrack.Server.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class added_cargo_status_column_in_the_cargo_table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Cargos",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "Cargos");
        }
    }
}
