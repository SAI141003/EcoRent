using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EcoRent.Migrations
{
    /// <inheritdoc />
    public partial class SeedEVsFinal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Vehicles",
                columns: new[] { "VehicleID", "CreatedAt", "CreatedByAdminID", "DailyRate", "EcoRating", "FuelType", "Make", "Model", "ModifiedByAdminID", "Name", "Status", "UpdatedAt", "Year" },
                values: new object[,]
                {
                    { 9, new DateTime(2025, 11, 5, 14, 0, 0, 0, DateTimeKind.Unspecified), null, 150m, "A+", "Electric", "Audi", "e-tron", null, "Audi e-tron", "Available", new DateTime(2025, 11, 5, 14, 0, 0, 0, DateTimeKind.Unspecified), 2022 },
                    { 10, new DateTime(2025, 11, 5, 14, 0, 0, 0, DateTimeKind.Unspecified), null, 85m, "A", "Electric", "Volkswagen", "ID.4", null, "Volkswagen ID.4", "Available", new DateTime(2025, 11, 5, 14, 0, 0, 0, DateTimeKind.Unspecified), 2023 },
                    { 11, new DateTime(2025, 11, 6, 15, 0, 0, 0, DateTimeKind.Unspecified), null, 250m, "A+", "Electric", "Porsche", "Taycan", null, "Porsche Taycan", "Available", new DateTime(2025, 11, 6, 15, 0, 0, 0, DateTimeKind.Unspecified), 2023 },
                    { 12, new DateTime(2025, 11, 6, 15, 0, 0, 0, DateTimeKind.Unspecified), null, 220m, "A+", "Electric", "Rivian", "R1T", null, "Rivian R1T", "Available", new DateTime(2025, 11, 6, 15, 0, 0, 0, DateTimeKind.Unspecified), 2023 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 12);
        }
    }
}
