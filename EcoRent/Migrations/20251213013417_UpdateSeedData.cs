using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EcoRent.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    Price = table.Column<decimal>(type: "TEXT", nullable: false),
                    ImageUrl = table.Column<string>(type: "TEXT", nullable: true),
                    Category = table.Column<string>(type: "TEXT", nullable: false),
                    IsAvailable = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Vehicles",
                columns: new[] { "VehicleID", "CreatedAt", "CreatedByUserId", "DailyRate", "EcoRating", "FuelType", "Make", "Model", "ModifiedByUserId", "Name", "Status", "UpdatedAt", "Year" },
                values: new object[,]
                {
                    { 13, new DateTime(2025, 11, 7, 16, 0, 0, 0, DateTimeKind.Unspecified), null, 130m, "A+", "Electric", "Tesla", "Model Y", null, "Tesla Model Y", "Available", new DateTime(2025, 11, 7, 16, 0, 0, 0, DateTimeKind.Unspecified), 2023 },
                    { 14, new DateTime(2025, 11, 7, 16, 0, 0, 0, DateTimeKind.Unspecified), null, 85m, "A", "Hybrid", "Honda", "Clarity", null, "Honda Clarity", "Available", new DateTime(2025, 11, 7, 16, 0, 0, 0, DateTimeKind.Unspecified), 2022 },
                    { 15, new DateTime(2025, 11, 8, 17, 0, 0, 0, DateTimeKind.Unspecified), null, 110m, "A+", "Electric", "Polestar", "2", null, "Polestar 2", "Available", new DateTime(2025, 11, 8, 17, 0, 0, 0, DateTimeKind.Unspecified), 2023 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 15);
        }
    }
}
