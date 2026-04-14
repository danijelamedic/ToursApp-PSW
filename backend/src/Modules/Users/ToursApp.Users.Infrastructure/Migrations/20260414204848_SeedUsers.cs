using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ToursApp.Users.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "BlockCount", "Email", "FailedLoginAttempts", "FirstName", "IsBlocked", "LastName", "PasswordHash", "Role", "Username", "WantsRecommendations" },
                values: new object[,]
                {
                    { 1L, 0, "slike.rimini2024@gmail.com", 0, "Admin", false, "Admin", "$2a$11$zMCIobvDdvzCm3oHA5Z.DexLpnjuHY54x9BA91ckLEsMkD.qtdJsm", 2, "admin", false },
                    { 2L, 0, "slike.rimini2024@gmail.com", 0, "Guide", false, "One", "$2a$11$8v4vuL1aSX8AcIi3u9eUauIvH8xrni9SEG1r13j3P9qeYw4hKZRVO", 1, "guide1", false }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1L);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2L);
        }
    }
}
