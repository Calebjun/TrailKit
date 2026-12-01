using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrailKit.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddGearForeignKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceRecords_Gear_GearId",
                table: "MaintenanceRecords",
                column: "GearId",
                principalTable: "Gear",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Rentals_Gear_GearId",
                table: "Rentals",
                column: "GearId",
                principalTable: "Gear",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceRecords_Gear_GearId",
                table: "MaintenanceRecords");

            migrationBuilder.DropForeignKey(
                name: "FK_Rentals_Gear_GearId",
                table: "Rentals");
        }
    }
}
