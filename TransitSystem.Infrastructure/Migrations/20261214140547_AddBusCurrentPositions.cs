using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TransitSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddBusCurrentPositions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "bus_current_positions",
                columns: table => new
                {
                    bus_id = table.Column<int>(type: "integer", nullable: false),
                    latitude = table.Column<double>(type: "double precision", nullable: false),
                    longitude = table.Column<double>(type: "double precision", nullable: false),
                    heading = table.Column<double>(type: "double precision", nullable: true),
                    speed_kmh = table.Column<double>(type: "double precision", nullable: true),
                    direction = table.Column<short>(type: "smallint", nullable: false),
                    recorded_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bus_current_positions", x => x.bus_id);
                    table.ForeignKey(
                        name: "fk_bus_current_positions_buses_bus_id",
                        column: x => x.bus_id,
                        principalTable: "buses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bus_current_positions");
        }
    }
}
