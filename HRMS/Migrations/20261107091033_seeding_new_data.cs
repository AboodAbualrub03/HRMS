using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HRMS.Migrations
{
    /// <inheritdoc />
    public partial class seeding_new_data : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "Id", "Description", "FloorNumber", "Name" },
                values: new object[,]
                {
                    { 1L, "Software Development & Infrastructure", 3, "IT Department" },
                    { 2L, "Human Resources & Recruitment", 2, "HR Department" },
                    { 3L, "Accounts & Payroll", 1, "Finance Department" },
                    { 4L, "Digital Marketing & Sales", 4, "Marketing Department" },
                    { 5L, "Logistics & Facility Management", 0, "Operations Department" }
                });

            migrationBuilder.UpdateData(
                table: "Lookups",
                keyColumn: "Id",
                keyValue: 7L,
                column: "Name",
                value: "Administrative");

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "HashedPassword", "IsAdmin", "Username" },
                values: new object[,]
                {
                    { 2L, "$2a$11$Dx9BCzZ2EOOtGddMK0GXsOZcwZ1N0r.FgXaz65w3VGuwn/Y8sjzt.", false, "khaled.omar" },
                    { 3L, "$2a$11$Dx9BCzZ2EOOtGddMK0GXsOZcwZ1N0r.FgXaz65w3VGuwn/Y8sjzt.", false, "sara.ahmad" },
                    { 4L, "$2a$11$Dx9BCzZ2EOOtGddMK0GXsOZcwZ1N0r.FgXaz65w3VGuwn/Y8sjzt.", false, "rami.naser" },
                    { 5L, "$2a$11$Dx9BCzZ2EOOtGddMK0GXsOZcwZ1N0r.FgXaz65w3VGuwn/Y8sjzt.", false, "lina.khalil" }
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "BirthDate", "DepartmentId", "Email", "EndDate", "FirstName", "IsActive", "LastName", "ManagerId", "PhoneNumber", "PositionId", "Salary", "StartDate", "UserId" },
                values: new object[,]
                {
                    { 1L, new DateTime(1988, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1L, "khaled.omar@company.com", null, "Khaled", true, "Omar", null, "0791234567", 2L, 1800.00m, new DateTime(2021, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 2L },
                    { 2L, new DateTime(1995, 7, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 1L, "sara.ahmad@company.com", null, "Sara", true, "Ahmad", 1L, "0788765432", 3L, 1200.00m, new DateTime(2023, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3L },
                    { 3L, new DateTime(1992, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 2L, "rami.naser@company.com", null, "Rami", true, "Naser", 1L, "0779988776", 4L, 1100.00m, new DateTime(2022, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 4L },
                    { 4L, new DateTime(1996, 2, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 3L, "lina.khalil@company.com", null, "Lina", true, "Khalil", 1L, "0795554433", 3L, 1000.00m, new DateTime(2023, 8, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 5L },
                    { 5L, new DateTime(1990, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 4L, "ahmad.zohair@company.com", null, "Ahmad", true, "Zohair", 1L, "0781112233", 2L, 1400.00m, new DateTime(2020, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 5L);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 2L);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 3L);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 4L);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 5L);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 2L);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 3L);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 4L);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 1L);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3L);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4L);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5L);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 1L);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2L);

            migrationBuilder.UpdateData(
                table: "Lookups",
                keyColumn: "Id",
                keyValue: 7L,
                column: "Name",
                value: "Adminstrative");
        }
    }
}
