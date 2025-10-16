using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Assignment1.Migrations
{
    /// <inheritdoc />
    public partial class TempMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: 1,
                column: "StartTimeDate",
                value: new DateTime(2025, 11, 4, 20, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: 2,
                column: "StartTimeDate",
                value: new DateTime(2025, 12, 4, 19, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: 3,
                column: "StartTimeDate",
                value: new DateTime(2026, 1, 4, 21, 0, 0, 0, DateTimeKind.Utc));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: 1,
                column: "StartTimeDate",
                value: new DateTime(2025, 11, 5, 1, 49, 59, 731, DateTimeKind.Utc).AddTicks(4555));

            migrationBuilder.UpdateData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: 2,
                column: "StartTimeDate",
                value: new DateTime(2025, 11, 25, 1, 49, 59, 731, DateTimeKind.Utc).AddTicks(5015));

            migrationBuilder.UpdateData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: 3,
                column: "StartTimeDate",
                value: new DateTime(2025, 12, 15, 1, 49, 59, 731, DateTimeKind.Utc).AddTicks(5019));
        }
    }
}
