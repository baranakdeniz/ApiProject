using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApiProject.WebApi.Migrations
{
    public partial class Mig_Update_Reservation_Column_Name : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Status",
                table: "Reservations",
                newName: "ReservationStatus");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ReservationStatus",
                table: "Reservations",
                newName: "Status");
        }
    }
}
