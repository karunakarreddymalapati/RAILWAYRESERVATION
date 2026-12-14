
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RAILWAYRESERVATION.Migrations
{
    public partial class AddPassengerAgeGenderTravelClass : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Gender",
                table: "Bookings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "PassengerAge",
                table: "Bookings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "TravelClass",
                table: "Bookings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Gender",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "PassengerAge",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "TravelClass",
                table: "Bookings");
        }
    }
}
