using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrailKit.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddGearAndReservations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Gear",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SerialNumber = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    PurchasePrice = table.Column<double>(type: "REAL", precision: 18, scale: 2, nullable: false),
                    Lifespan = table.Column<int>(type: "INTEGER", nullable: false),
                    DailyRate = table.Column<double>(type: "REAL", precision: 18, scale: 2, nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false),
                    UseCount = table.Column<int>(type: "INTEGER", nullable: false),
                    GearType = table.Column<string>(type: "TEXT", maxLength: 5, nullable: false),
                    BikeType = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    AgeGroup = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    Size = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    KayakType = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    SeatingStyle = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    NumSeats = table.Column<int>(type: "INTEGER", nullable: true),
                    WeightCapacity = table.Column<int>(type: "INTEGER", nullable: true),
                    Length = table.Column<double>(type: "REAL", precision: 18, scale: 2, nullable: true),
                    TentType = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    SleepingCapacity = table.Column<int>(type: "INTEGER", nullable: true),
                    Weight = table.Column<double>(type: "REAL", precision: 18, scale: 2, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gear", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Reservations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CustomerId = table.Column<int>(type: "INTEGER", nullable: false),
                    GearId = table.Column<int>(type: "INTEGER", nullable: false),
                    PickupDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ReturnDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    RentalPrice = table.Column<double>(type: "REAL", nullable: false),
                    DepositAmount = table.Column<double>(type: "REAL", nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reservations_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Rentals_ReservationId",
                table: "Rentals",
                column: "ReservationId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_CustomerId",
                table: "Reservations",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_GearId_Status",
                table: "Reservations",
                columns: new[] { "GearId", "Status" });

            migrationBuilder.AddForeignKey(
                name: "FK_Rentals_Reservations_ReservationId",
                table: "Rentals",
                column: "ReservationId",
                principalTable: "Reservations",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Rentals_Reservations_ReservationId",
                table: "Rentals");

            migrationBuilder.DropTable(
                name: "Gear");

            migrationBuilder.DropTable(
                name: "Reservations");

            migrationBuilder.DropIndex(
                name: "IX_Rentals_ReservationId",
                table: "Rentals");
        }
    }
}
