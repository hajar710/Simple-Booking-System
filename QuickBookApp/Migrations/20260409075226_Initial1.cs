using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuickBookApp.Migrations
{
    /// <inheritdoc />
    public partial class Initial1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AppointmentDate", "CreatedAt" },
                values: new object[] { new DateTime(2026, 1, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 4, 9, 9, 52, 24, 614, DateTimeKind.Local).AddTicks(3415) });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "AppointmentDate", "CreatedAt" },
                values: new object[] { new DateTime(2026, 1, 5, 10, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 4, 9, 9, 52, 24, 616, DateTimeKind.Local).AddTicks(3849) });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "AppointmentDate", "CreatedAt" },
                values: new object[] { new DateTime(2026, 10, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 4, 9, 9, 52, 24, 616, DateTimeKind.Local).AddTicks(3881) });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "AppointmentDate", "CreatedAt" },
                values: new object[] { new DateTime(2026, 2, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 4, 9, 9, 52, 24, 616, DateTimeKind.Local).AddTicks(3884) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AppointmentDate", "CreatedAt" },
                values: new object[] { new DateTime(2026, 4, 10, 9, 49, 2, 810, DateTimeKind.Local).AddTicks(1033), new DateTime(2026, 4, 9, 9, 49, 2, 806, DateTimeKind.Local).AddTicks(7849) });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "AppointmentDate", "CreatedAt" },
                values: new object[] { new DateTime(2026, 4, 11, 9, 49, 2, 810, DateTimeKind.Local).AddTicks(2100), new DateTime(2026, 4, 9, 9, 49, 2, 810, DateTimeKind.Local).AddTicks(2093) });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "AppointmentDate", "CreatedAt" },
                values: new object[] { new DateTime(2026, 4, 12, 9, 49, 2, 810, DateTimeKind.Local).AddTicks(2113), new DateTime(2026, 4, 9, 9, 49, 2, 810, DateTimeKind.Local).AddTicks(2111) });

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "AppointmentDate", "CreatedAt" },
                values: new object[] { new DateTime(2026, 4, 13, 9, 49, 2, 810, DateTimeKind.Local).AddTicks(2119), new DateTime(2026, 4, 9, 9, 49, 2, 810, DateTimeKind.Local).AddTicks(2115) });
        }
    }
}
