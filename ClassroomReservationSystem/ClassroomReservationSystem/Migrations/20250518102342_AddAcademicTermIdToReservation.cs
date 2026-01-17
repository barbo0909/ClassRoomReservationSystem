using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClassroomReservationSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddAcademicTermIdToReservation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AcademicTermId",
                table: "Reservations",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_AcademicTermId",
                table: "Reservations",
                column: "AcademicTermId");

            migrationBuilder.AddForeignKey(
                name: "FK_Reservations_AcademicTerms_AcademicTermId",
                table: "Reservations",
                column: "AcademicTermId",
                principalTable: "AcademicTerms",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reservations_AcademicTerms_AcademicTermId",
                table: "Reservations");

            migrationBuilder.DropIndex(
                name: "IX_Reservations_AcademicTermId",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "AcademicTermId",
                table: "Reservations");
        }
    }
}
