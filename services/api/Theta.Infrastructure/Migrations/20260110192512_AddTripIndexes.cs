using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Theta.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTripIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_TravelRequests_CreatedAt",
                table: "TravelRequests",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_TravelRequests_OriginAirport_DestinationAirport",
                table: "TravelRequests",
                columns: new[] { "OriginAirport", "DestinationAirport" });

            migrationBuilder.CreateIndex(
                name: "IX_TravelRequests_Status",
                table: "TravelRequests",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_TravelRequests_TravelDate",
                table: "TravelRequests",
                column: "TravelDate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TravelRequests_CreatedAt",
                table: "TravelRequests");

            migrationBuilder.DropIndex(
                name: "IX_TravelRequests_OriginAirport_DestinationAirport",
                table: "TravelRequests");

            migrationBuilder.DropIndex(
                name: "IX_TravelRequests_Status",
                table: "TravelRequests");

            migrationBuilder.DropIndex(
                name: "IX_TravelRequests_TravelDate",
                table: "TravelRequests");
        }
    }
}
