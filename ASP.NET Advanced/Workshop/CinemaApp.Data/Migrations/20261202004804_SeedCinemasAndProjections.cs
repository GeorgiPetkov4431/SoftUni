using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CinemaApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedCinemasAndProjections : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Cinemas",
                columns: new[] { "Id", "IsDeleted", "Location", "Name" },
                values: new object[,]
                {
                    { new Guid("d8f6c4a1-8c4a-4a2d-9e1b-2e5b7c8f9011"), false, "Sofia", "Cinema City" },
                    { new Guid("e7a5b3c2-9d5b-4b3e-8f2c-3f6c8d9a0122"), false, "Plovdiv", "Arena Cinema" },
                    { new Guid("f6b4a2d3-0e6c-4c4f-9a3d-4a7d9e0b1233"), false, "Varna", "Grand Cinema" }
                });

            migrationBuilder.InsertData(
                table: "Projections",
                columns: new[] { "Id", "AvailableTickets", "CinemaId", "IsDeleted", "MovieId", "Showtime" },
                values: new object[,]
                {
                    { new Guid("a1b2c3d4-e5f6-4789-a012-3456789abcde"), 120, new Guid("d8f6c4a1-8c4a-4a2d-9e1b-2e5b7c8f9011"), false, new Guid("4571bf2f-dbb3-446c-a92a-07cb77f47ed0"), new DateTime(2026, 1, 15, 18, 30, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("b2c3d4e5-f6a7-4890-b123-456789abcdef"), 100, new Guid("e7a5b3c2-9d5b-4b3e-8f2c-3f6c8d9a0122"), false, new Guid("e673a37c-8ffc-46bf-a66d-18b8078d7c94"), new DateTime(2026, 1, 16, 20, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("c3d4e5f6-a7b8-4901-c234-56789abcdef0"), 80, new Guid("f6b4a2d3-0e6c-4c4f-9a3d-4a7d9e0b1233"), false, new Guid("2f22c0dd-f7b9-46c3-a753-0d076dafb489"), new DateTime(2026, 1, 17, 21, 15, 0, 0, DateTimeKind.Unspecified) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "Id",
                keyValue: new Guid("a1b2c3d4-e5f6-4789-a012-3456789abcde"));

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "Id",
                keyValue: new Guid("b2c3d4e5-f6a7-4890-b123-456789abcdef"));

            migrationBuilder.DeleteData(
                table: "Projections",
                keyColumn: "Id",
                keyValue: new Guid("c3d4e5f6-a7b8-4901-c234-56789abcdef0"));

            migrationBuilder.DeleteData(
                table: "Cinemas",
                keyColumn: "Id",
                keyValue: new Guid("d8f6c4a1-8c4a-4a2d-9e1b-2e5b7c8f9011"));

            migrationBuilder.DeleteData(
                table: "Cinemas",
                keyColumn: "Id",
                keyValue: new Guid("e7a5b3c2-9d5b-4b3e-8f2c-3f6c8d9a0122"));

            migrationBuilder.DeleteData(
                table: "Cinemas",
                keyColumn: "Id",
                keyValue: new Guid("f6b4a2d3-0e6c-4c4f-9a3d-4a7d9e0b1233"));
        }
    }
}
