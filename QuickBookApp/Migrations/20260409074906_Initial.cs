using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace QuickBookApp.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Service = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AppointmentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "Id", "AppointmentDate", "CreatedAt", "CustomerName", "IsDeleted", "Phone", "Service", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 4, 10, 9, 49, 2, 810, DateTimeKind.Local).AddTicks(1033), new DateTime(2026, 4, 9, 9, 49, 2, 806, DateTimeKind.Local).AddTicks(7849), "John Doe", false, "123-456-7890", "Haircut", null },
                    { 2, new DateTime(2026, 4, 11, 9, 49, 2, 810, DateTimeKind.Local).AddTicks(2100), new DateTime(2026, 4, 9, 9, 49, 2, 810, DateTimeKind.Local).AddTicks(2093), "Jane Smith", false, "987-654-3210", "Manicure", null },
                    { 3, new DateTime(2026, 4, 12, 9, 49, 2, 810, DateTimeKind.Local).AddTicks(2113), new DateTime(2026, 4, 9, 9, 49, 2, 810, DateTimeKind.Local).AddTicks(2111), "Alice Johnson", false, "555-123-4567", "Massage", null },
                    { 4, new DateTime(2026, 4, 13, 9, 49, 2, 810, DateTimeKind.Local).AddTicks(2119), new DateTime(2026, 4, 9, 9, 49, 2, 810, DateTimeKind.Local).AddTicks(2115), "Bob Brown", false, "444-987-6543", "Facial", null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Bookings");
        }
    }
}
