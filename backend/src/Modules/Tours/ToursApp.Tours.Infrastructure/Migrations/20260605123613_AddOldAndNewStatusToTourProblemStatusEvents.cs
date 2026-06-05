using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ToursApp.Tours.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddOldAndNewStatusToTourProblemStatusEvents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Status",
                table: "TourProblemStatusEvents",
                newName: "OldStatus");

            migrationBuilder.AddColumn<int>(
                name: "NewStatus",
                table: "TourProblemStatusEvents",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NewStatus",
                table: "TourProblemStatusEvents");

            migrationBuilder.RenameColumn(
                name: "OldStatus",
                table: "TourProblemStatusEvents",
                newName: "Status");
        }
    }
}
