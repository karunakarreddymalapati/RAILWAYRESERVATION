using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RAILWAYRESERVATION.Migrations
{
    /// <inheritdoc />
    public partial class AddCoachAndBerthPreference : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Id",
                table: "BookingPassengers",
                newName: "BookingPassengerId");

            migrationBuilder.AddColumn<string>(
                name: "BerthPreference",
                table: "BookingPassengers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CoachNumber",
                table: "BookingPassengers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BerthPreference",
                table: "BookingPassengers");

            migrationBuilder.DropColumn(
                name: "CoachNumber",
                table: "BookingPassengers");

            migrationBuilder.RenameColumn(
                name: "BookingPassengerId",
                table: "BookingPassengers",
                newName: "Id");
        }
    }
}
