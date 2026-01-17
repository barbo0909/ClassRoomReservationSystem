using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClassroomReservationSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddReservationIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "TimeSlot",
                table: "Reservations",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Classroom",
                table: "Reservations",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_Classroom",
                table: "Reservations",
                column: "Classroom");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_Date",
                table: "Reservations",
                column: "Date");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_TimeSlot",
                table: "Reservations",
                column: "TimeSlot");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Reservations_Classroom",
                table: "Reservations");

            migrationBuilder.DropIndex(
                name: "IX_Reservations_Date",
                table: "Reservations");

            migrationBuilder.DropIndex(
                name: "IX_Reservations_TimeSlot",
                table: "Reservations");

            migrationBuilder.AlterColumn<string>(
                name: "TimeSlot",
                table: "Reservations",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "Classroom",
                table: "Reservations",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
