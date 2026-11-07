using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HRMS.Migrations
{
    /// <inheritdoc />
    public partial class seeding_vacation_table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Lookups",
                keyColumn: "Id",
                keyValue: 10L,
                column: "Name",
                value: "Annual Leave");

            migrationBuilder.UpdateData(
                table: "Lookups",
                keyColumn: "Id",
                keyValue: 11L,
                column: "Name",
                value: "Sick Leave");

            migrationBuilder.UpdateData(
                table: "Lookups",
                keyColumn: "Id",
                keyValue: 12L,
                column: "Name",
                value: "Unpaid Leave");

            migrationBuilder.InsertData(
                table: "Vacations",
                columns: new[] { "Id", "CreationDate", "EmployeeId", "EndDate", "Notes", "StartDate", "TypedId" },
                values: new object[,]
                {
                    { 1L, new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 2L, new DateTime(2026, 2, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Family trip", new DateTime(2026, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 10L },
                    { 2L, new DateTime(2026, 2, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 3L, new DateTime(2026, 2, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Flu and medical rest", new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 11L },
                    { 3L, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1L, new DateTime(2026, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Summer vacation", new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 10L },
                    { 4L, new DateTime(2026, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 4L, new DateTime(2026, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Personal reasons", new DateTime(2026, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 12L },
                    { 5L, new DateTime(2026, 5, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 5L, new DateTime(2026, 5, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dental surgery recovery", new DateTime(2026, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 11L }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Vacations",
                keyColumn: "Id",
                keyValue: 1L);

            migrationBuilder.DeleteData(
                table: "Vacations",
                keyColumn: "Id",
                keyValue: 2L);

            migrationBuilder.DeleteData(
                table: "Vacations",
                keyColumn: "Id",
                keyValue: 3L);

            migrationBuilder.DeleteData(
                table: "Vacations",
                keyColumn: "Id",
                keyValue: 4L);

            migrationBuilder.DeleteData(
                table: "Vacations",
                keyColumn: "Id",
                keyValue: 5L);

            migrationBuilder.UpdateData(
                table: "Lookups",
                keyColumn: "Id",
                keyValue: 10L,
                column: "Name",
                value: "Annual Vacation");

            migrationBuilder.UpdateData(
                table: "Lookups",
                keyColumn: "Id",
                keyValue: 11L,
                column: "Name",
                value: "Sick Vacation");

            migrationBuilder.UpdateData(
                table: "Lookups",
                keyColumn: "Id",
                keyValue: 12L,
                column: "Name",
                value: "Unpaid Vacation");
        }
    }
}
