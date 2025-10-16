using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Assignment1.Migrations
{
    /// <inheritdoc />
    public partial class SeedEventsAndCategories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "Name" },
                values: new object[,]
                {
                    { 1, "KPOP Concert" },
                    { 2, "R&B Concerts" },
                    { 3, "Others" }
                });

            migrationBuilder.InsertData(
                table: "Events",
                columns: new[] { "EventId", "CategoryId", "StartTimeDate", "TicketPrice", "TicketsAvailable", "TicketsPurchased", "Title" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 11, 5, 1, 49, 59, 731, DateTimeKind.Utc).AddTicks(4555), 30m, 7, 0, "Enhypen: WALK THE LINE" },
                    { 2, 2, new DateTime(2025, 11, 25, 1, 49, 59, 731, DateTimeKind.Utc).AddTicks(5015), 30m, 4, 0, "Sabrina Carpenter: SHORT N'SWEET" },
                    { 3, 2, new DateTime(2025, 12, 15, 1, 49, 59, 731, DateTimeKind.Utc).AddTicks(5019), 30m, 3, 0, "The Weeknd: After Hours Til Dawn" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2);
        }
    }
}
