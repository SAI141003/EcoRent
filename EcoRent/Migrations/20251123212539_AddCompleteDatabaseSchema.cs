using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EcoRent.Migrations
{
    /// <inheritdoc />
    public partial class AddCompleteDatabaseSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Admins_ApprovedByAdminID",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Admins_CreatedByAdminID",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_AspNetUsers_UserId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Customers_CustomerID",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Reservations_ReservationID",
                table: "Payments");

            migrationBuilder.DropForeignKey(
                name: "FK_Vehicles_Admins_CreatedByAdminID",
                table: "Vehicles");

            migrationBuilder.DropForeignKey(
                name: "FK_Vehicles_Admins_ModifiedByAdminID",
                table: "Vehicles");

            migrationBuilder.DropTable(
                name: "ReservationExtras");

            migrationBuilder.DropTable(
                name: "Reservations");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "User");

            migrationBuilder.DropTable(
                name: "Admins");

            migrationBuilder.DropIndex(
                name: "IX_Vehicles_CreatedByAdminID",
                table: "Vehicles");

            migrationBuilder.DropIndex(
                name: "IX_Vehicles_ModifiedByAdminID",
                table: "Vehicles");

            migrationBuilder.DropIndex(
                name: "IX_Payments_ReservationID",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_CreatedByAdminID",
                table: "Bookings");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_CustomerID",
                table: "Bookings");

            migrationBuilder.DropPrimaryKey(
                name: "PK_BookingExtras",
                table: "BookingExtras");

            migrationBuilder.DropColumn(
                name: "CreatedByAdminID",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "ModifiedByAdminID",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "ReservationID",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "CreatedByAdminID",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "CustomerID",
                table: "Bookings");

            migrationBuilder.RenameColumn(
                name: "ApprovedByAdminID",
                table: "Bookings",
                newName: "ApprovedByAdminId");

            migrationBuilder.RenameIndex(
                name: "IX_Bookings_ApprovedByAdminID",
                table: "Bookings",
                newName: "IX_Bookings_ApprovedByAdminId");

            migrationBuilder.AddColumn<string>(
                name: "CreatedByUserId",
                table: "Vehicles",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedByUserId",
                table: "Vehicles",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Payments",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Method",
                table: "Payments",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Extras",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "Bookings",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ApprovedByAdminId",
                table: "Bookings",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BookingExtraID",
                table: "BookingExtras",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0)
                .Annotation("Sqlite:Autoincrement", true);

            migrationBuilder.AddColumn<decimal>(
                name: "PricePerDay",
                table: "BookingExtras",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "AspNetUsers",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedAt",
                table: "AspNetUsers",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovedByAdminId",
                table: "AspNetUsers",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DriverLicenseNumber",
                table: "AspNetUsers",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "AspNetUsers",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddPrimaryKey(
                name: "PK_BookingExtras",
                table: "BookingExtras",
                column: "BookingExtraID");

            migrationBuilder.InsertData(
                table: "Extras",
                columns: new[] { "ExtraID", "CreatedAt", "Description", "IsActive", "Name", "PricePerDay" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 11, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Advanced GPS system with real-time traffic", true, "GPS Navigation", 5.00m },
                    { 2, new DateTime(2025, 11, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Safety-approved child seat for ages 1-7", true, "Child Seat", 10.00m },
                    { 3, new DateTime(2025, 11, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Add an additional authorized driver", true, "Additional Driver", 15.00m },
                    { 4, new DateTime(2025, 11, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "24/7 roadside assistance coverage", true, "Roadside Assistance", 8.00m },
                    { 5, new DateTime(2025, 11, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "High-speed portable EV charger", true, "Portable Charger", 12.00m }
                });

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 1,
                columns: new[] { "CreatedByUserId", "ModifiedByUserId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 2,
                columns: new[] { "CreatedByUserId", "ModifiedByUserId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 3,
                columns: new[] { "CreatedByUserId", "ModifiedByUserId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 4,
                columns: new[] { "CreatedByUserId", "ModifiedByUserId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 5,
                columns: new[] { "CreatedByUserId", "ModifiedByUserId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 6,
                columns: new[] { "CreatedByUserId", "ModifiedByUserId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 7,
                columns: new[] { "CreatedByUserId", "ModifiedByUserId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 8,
                columns: new[] { "CreatedByUserId", "ModifiedByUserId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 9,
                columns: new[] { "CreatedByUserId", "ModifiedByUserId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 10,
                columns: new[] { "CreatedByUserId", "ModifiedByUserId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 11,
                columns: new[] { "CreatedByUserId", "ModifiedByUserId" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 12,
                columns: new[] { "CreatedByUserId", "ModifiedByUserId" },
                values: new object[] { null, null });

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_CreatedByUserId",
                table: "Vehicles",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_ModifiedByUserId",
                table: "Vehicles",
                column: "ModifiedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_BookingExtras_BookingID",
                table: "BookingExtras",
                column: "BookingID");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_ApprovedByAdminId",
                table: "AspNetUsers",
                column: "ApprovedByAdminId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_AspNetUsers_ApprovedByAdminId",
                table: "AspNetUsers",
                column: "ApprovedByAdminId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_AspNetUsers_ApprovedByAdminId",
                table: "Bookings",
                column: "ApprovedByAdminId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_AspNetUsers_UserId",
                table: "Bookings",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Vehicles_AspNetUsers_CreatedByUserId",
                table: "Vehicles",
                column: "CreatedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Vehicles_AspNetUsers_ModifiedByUserId",
                table: "Vehicles",
                column: "ModifiedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_AspNetUsers_ApprovedByAdminId",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_AspNetUsers_ApprovedByAdminId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_AspNetUsers_UserId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Vehicles_AspNetUsers_CreatedByUserId",
                table: "Vehicles");

            migrationBuilder.DropForeignKey(
                name: "FK_Vehicles_AspNetUsers_ModifiedByUserId",
                table: "Vehicles");

            migrationBuilder.DropIndex(
                name: "IX_Vehicles_CreatedByUserId",
                table: "Vehicles");

            migrationBuilder.DropIndex(
                name: "IX_Vehicles_ModifiedByUserId",
                table: "Vehicles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_BookingExtras",
                table: "BookingExtras");

            migrationBuilder.DropIndex(
                name: "IX_BookingExtras_BookingID",
                table: "BookingExtras");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_ApprovedByAdminId",
                table: "AspNetUsers");

            migrationBuilder.DeleteData(
                table: "Extras",
                keyColumn: "ExtraID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Extras",
                keyColumn: "ExtraID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Extras",
                keyColumn: "ExtraID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Extras",
                keyColumn: "ExtraID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Extras",
                keyColumn: "ExtraID",
                keyValue: 5);

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "ModifiedByUserId",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Extras");

            migrationBuilder.DropColumn(
                name: "BookingExtraID",
                table: "BookingExtras");

            migrationBuilder.DropColumn(
                name: "PricePerDay",
                table: "BookingExtras");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "ApprovedAt",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "ApprovedByAdminId",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "DriverLicenseNumber",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "AspNetUsers");

            migrationBuilder.RenameColumn(
                name: "ApprovedByAdminId",
                table: "Bookings",
                newName: "ApprovedByAdminID");

            migrationBuilder.RenameIndex(
                name: "IX_Bookings_ApprovedByAdminId",
                table: "Bookings",
                newName: "IX_Bookings_ApprovedByAdminID");

            migrationBuilder.AddColumn<int>(
                name: "CreatedByAdminID",
                table: "Vehicles",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ModifiedByAdminID",
                table: "Vehicles",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Payments",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<string>(
                name: "Method",
                table: "Payments",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AddColumn<int>(
                name: "ReservationID",
                table: "Payments",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "Bookings",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<int>(
                name: "ApprovedByAdminID",
                table: "Bookings",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedByAdminID",
                table: "Bookings",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CustomerID",
                table: "Bookings",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_BookingExtras",
                table: "BookingExtras",
                columns: new[] { "BookingID", "ExtraID" });

            migrationBuilder.CreateTable(
                name: "Admins",
                columns: table => new
                {
                    AdminID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    FullName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: false),
                    Role = table.Column<string>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Admins", x => x.AdminID);
                });

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    UserID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    FirstName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.UserID);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CreatedByAdminID = table.Column<int>(type: "INTEGER", nullable: true),
                    Address = table.Column<string>(type: "TEXT", nullable: true),
                    DriverLicenseNumber = table.Column<string>(type: "TEXT", nullable: true),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    FullName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    Phone = table.Column<string>(type: "TEXT", maxLength: 15, nullable: false),
                    RegistrationDate = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerID);
                    table.ForeignKey(
                        name: "FK_Customers_Admins_CreatedByAdminID",
                        column: x => x.CreatedByAdminID,
                        principalTable: "Admins",
                        principalColumn: "AdminID");
                });

            migrationBuilder.CreateTable(
                name: "Reservations",
                columns: table => new
                {
                    ReservationID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserID = table.Column<int>(type: "INTEGER", nullable: false),
                    VehicleID = table.Column<int>(type: "INTEGER", nullable: false),
                    CustomerID = table.Column<int>(type: "INTEGER", nullable: true),
                    EndDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    StartDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservations", x => x.ReservationID);
                    table.ForeignKey(
                        name: "FK_Reservations_Customers_CustomerID",
                        column: x => x.CustomerID,
                        principalTable: "Customers",
                        principalColumn: "CustomerID");
                    table.ForeignKey(
                        name: "FK_Reservations_User_UserID",
                        column: x => x.UserID,
                        principalTable: "User",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reservations_Vehicles_VehicleID",
                        column: x => x.VehicleID,
                        principalTable: "Vehicles",
                        principalColumn: "VehicleID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReservationExtras",
                columns: table => new
                {
                    ReservationID = table.Column<int>(type: "INTEGER", nullable: false),
                    ExtraID = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReservationExtras", x => new { x.ReservationID, x.ExtraID });
                    table.ForeignKey(
                        name: "FK_ReservationExtras_Extras_ExtraID",
                        column: x => x.ExtraID,
                        principalTable: "Extras",
                        principalColumn: "ExtraID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReservationExtras_Reservations_ReservationID",
                        column: x => x.ReservationID,
                        principalTable: "Reservations",
                        principalColumn: "ReservationID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 1,
                columns: new[] { "CreatedByAdminID", "ModifiedByAdminID" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 2,
                columns: new[] { "CreatedByAdminID", "ModifiedByAdminID" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 3,
                columns: new[] { "CreatedByAdminID", "ModifiedByAdminID" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 4,
                columns: new[] { "CreatedByAdminID", "ModifiedByAdminID" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 5,
                columns: new[] { "CreatedByAdminID", "ModifiedByAdminID" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 6,
                columns: new[] { "CreatedByAdminID", "ModifiedByAdminID" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 7,
                columns: new[] { "CreatedByAdminID", "ModifiedByAdminID" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 8,
                columns: new[] { "CreatedByAdminID", "ModifiedByAdminID" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 9,
                columns: new[] { "CreatedByAdminID", "ModifiedByAdminID" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 10,
                columns: new[] { "CreatedByAdminID", "ModifiedByAdminID" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 11,
                columns: new[] { "CreatedByAdminID", "ModifiedByAdminID" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "Vehicles",
                keyColumn: "VehicleID",
                keyValue: 12,
                columns: new[] { "CreatedByAdminID", "ModifiedByAdminID" },
                values: new object[] { null, null });

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_CreatedByAdminID",
                table: "Vehicles",
                column: "CreatedByAdminID");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_ModifiedByAdminID",
                table: "Vehicles",
                column: "ModifiedByAdminID");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_ReservationID",
                table: "Payments",
                column: "ReservationID");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_CreatedByAdminID",
                table: "Bookings",
                column: "CreatedByAdminID");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_CustomerID",
                table: "Bookings",
                column: "CustomerID");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_CreatedByAdminID",
                table: "Customers",
                column: "CreatedByAdminID");

            migrationBuilder.CreateIndex(
                name: "IX_ReservationExtras_ExtraID",
                table: "ReservationExtras",
                column: "ExtraID");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_CustomerID",
                table: "Reservations",
                column: "CustomerID");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_UserID",
                table: "Reservations",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_VehicleID",
                table: "Reservations",
                column: "VehicleID");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Admins_ApprovedByAdminID",
                table: "Bookings",
                column: "ApprovedByAdminID",
                principalTable: "Admins",
                principalColumn: "AdminID");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Admins_CreatedByAdminID",
                table: "Bookings",
                column: "CreatedByAdminID",
                principalTable: "Admins",
                principalColumn: "AdminID");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_AspNetUsers_UserId",
                table: "Bookings",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Customers_CustomerID",
                table: "Bookings",
                column: "CustomerID",
                principalTable: "Customers",
                principalColumn: "CustomerID");

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Reservations_ReservationID",
                table: "Payments",
                column: "ReservationID",
                principalTable: "Reservations",
                principalColumn: "ReservationID");

            migrationBuilder.AddForeignKey(
                name: "FK_Vehicles_Admins_CreatedByAdminID",
                table: "Vehicles",
                column: "CreatedByAdminID",
                principalTable: "Admins",
                principalColumn: "AdminID");

            migrationBuilder.AddForeignKey(
                name: "FK_Vehicles_Admins_ModifiedByAdminID",
                table: "Vehicles",
                column: "ModifiedByAdminID",
                principalTable: "Admins",
                principalColumn: "AdminID");
        }
    }
}
