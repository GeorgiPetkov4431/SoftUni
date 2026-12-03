using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CinemaApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedTicketsForProjections : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Tickets",
                columns: new[] { "Id", "Price", "ProjectionId" },
                values: new object[,]
                {
                    { new Guid("d1e2f3a4-b5c6-4789-d012-3456789abcde"), 12.50m, new Guid("a1b2c3d4-e5f6-4789-a012-3456789abcde") },
                    { new Guid("e2f3a4b5-c6d7-4890-e123-456789abcdef"), 14.00m, new Guid("b2c3d4e5-f6a7-4890-b123-456789abcdef") },
                    { new Guid("f3a4b5c6-d7e8-4901-f234-56789abcdef0"), 15.50m, new Guid("c3d4e5f6-a7b8-4901-c234-56789abcdef0") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: new Guid("d1e2f3a4-b5c6-4789-d012-3456789abcde"));

            migrationBuilder.DeleteData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: new Guid("e2f3a4b5-c6d7-4890-e123-456789abcdef"));

            migrationBuilder.DeleteData(
                table: "Tickets",
                keyColumn: "Id",
                keyValue: new Guid("f3a4b5c6-d7e8-4901-f234-56789abcdef0"));
        }
    }
}
