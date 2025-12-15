using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EcoRent.Migrations
{
    /// <inheritdoc />
    public partial class SeedMoreVehicles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 11, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 11, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.InsertData(
                table: "Vehicles",
                columns: new[] { "VehicleID", "CreatedAt", "CreatedByAdminID", "DailyRate", "EcoRating", "FuelType", "Make", "Model", "ModifiedByAdminID", "Name", "Status", "UpdatedAt", "Year" },
                values: new object[,]
                {
                    { 3, new DateTime(2025, 11, 2, 11, 0, 0, 0, DateTimeKind.Unspecified), null, 65m, "A", "Electric", "Nissan", "Leaf", null, "Nissan Leaf", "Available", new DateTime(2025, 11, 2, 11, 0, 0, 0, DateTimeKind.Unspecified), 2021 },
                    { 4, new DateTime(2025, 11, 2, 11, 0, 0, 0, DateTimeKind.Unspecified), null, 95m, "A+", "Electric", "BMW", "i3", null, "BMW i3", "Available", new DateTime(2025, 11, 2, 11, 0, 0, 0, DateTimeKind.Unspecified), 2020 },
                    { 5, new DateTime(2025, 11, 3, 12, 0, 0, 0, DateTimeKind.Unspecified), null, 80m, "A", "Electric", "Hyundai", "Kona", null, "Hyundai Kona Electric", "Available", new DateTime(2025, 11, 3, 12, 0, 0, 0, DateTimeKind.Unspecified), 2022 },
                    { 6, new DateTime(2025, 11, 3, 12, 0, 0, 0, DateTimeKind.Unspecified), null, 70m, "A", "Electric", "Chevrolet", "Bolt", null, "Chevrolet Bolt", "Available", new DateTime(2025, 11, 3, 12, 0, 0, 0, DateTimeKind.Unspecified), 2021 },
                    { 7, new DateTime(2025, 11, 4, 13, 0, 0, 0, DateTimeKind.Unspecified), null, 140m, "A+", "Electric", "Ford", "Mach-E", null, "Ford Mustang Mach-E", "Available", new DateTime(2025, 11, 4, 13, 0, 0, 0, DateTimeKind.Unspecified), 2023 },
                    { 8, new DateTime(2025, 11, 4, 13, 0, 0, 0, DateTimeKind.Unspecified), null, 75m, "A", "Electric", "Kia", "Niro", null, "Kia Niro EV", "Available", new DateTime(2025, 11, 4, 13, 0, 0, 0, DateTimeKind.Unspecified), 2022 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 8);

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });
        }
    }
}
