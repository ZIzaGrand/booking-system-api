using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookingSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddIndexesAndConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CK_Rooms_Capacity_Positive",
                table: "Rooms",
                sql: "\"Capacity\" > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Rooms_PricePerHour_Positive",
                table: "Rooms",
                sql: "\"PricePerHour\" > 0");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_RoomId_StartAtUtc_EndAtUtc",
                table: "Bookings",
                columns: new[] { "RoomId", "StartAtUtc", "EndAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_Status",
                table: "Bookings",
                column: "Status");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Bookings_EndAtUtc_After_StartAtUtc",
                table: "Bookings",
                sql: "\"EndAtUtc\" > \"StartAtUtc\"");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Bookings_TotalPrice_NonNegative",
                table: "Bookings",
                sql: "\"TotalPrice\" >= 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Rooms_Capacity_Positive",
                table: "Rooms");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Rooms_PricePerHour_Positive",
                table: "Rooms");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_RoomId_StartAtUtc_EndAtUtc",
                table: "Bookings");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_Status",
                table: "Bookings");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Bookings_EndAtUtc_After_StartAtUtc",
                table: "Bookings");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Bookings_TotalPrice_NonNegative",
                table: "Bookings");
        }
    }
}
