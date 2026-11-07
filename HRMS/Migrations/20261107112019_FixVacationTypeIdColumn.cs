using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HRMS.Migrations
{
    /// <inheritdoc />
    public partial class FixVacationTypeIdColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Vacations_Lookups_TypedId",
                table: "Vacations");

            migrationBuilder.RenameColumn(
                name: "TypedId",
                table: "Vacations",
                newName: "TypeId");

            migrationBuilder.RenameIndex(
                name: "IX_Vacations_TypedId",
                table: "Vacations",
                newName: "IX_Vacations_TypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Vacations_Lookups_TypeId",
                table: "Vacations",
                column: "TypeId",
                principalTable: "Lookups",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Vacations_Lookups_TypeId",
                table: "Vacations");

            migrationBuilder.RenameColumn(
                name: "TypeId",
                table: "Vacations",
                newName: "TypedId");

            migrationBuilder.RenameIndex(
                name: "IX_Vacations_TypeId",
                table: "Vacations",
                newName: "IX_Vacations_TypedId");

            migrationBuilder.AddForeignKey(
                name: "FK_Vacations_Lookups_TypedId",
                table: "Vacations",
                column: "TypedId",
                principalTable: "Lookups",
                principalColumn: "Id");
        }
    }
}
