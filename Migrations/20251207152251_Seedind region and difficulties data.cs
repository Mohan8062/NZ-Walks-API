using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NZWalks.API.Migrations
{
    /// <inheritdoc />
    public partial class Seedindregionanddifficultiesdata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Difficulty",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("0dc4c3e5-fc4b-4715-ab38-536281809af8"), "Medium" },
                    { new Guid("45028e37-81bf-4de1-adff-b546d6404db7"), "Hard" },
                    { new Guid("e4602229-c350-4a32-b73e-099f5dc2c2e0"), "Easy" }
                });

            migrationBuilder.InsertData(
                table: "Regions",
                columns: new[] { "Id", "Code", "Name", "RegionImageUrl" },
                values: new object[,]
                {
                    { new Guid("1a4fc687-cc15-4cce-9e13-1f189fd97db3"), "NZ-WN", "Wellington", null },
                    { new Guid("6f59dc9c-5e80-458d-8480-fcff41cbb2f8"), "NZ-CN", "Canterbury", "https://example.com/images/canterbury.jpg" },
                    { new Guid("a3c4c2e1-9f72-4d91-bd2b-91c9841b8e11"), "NZ-N", "Northland", "https://example.com/images/northland.jpg" },
                    { new Guid("c89fe851-3c4d-4b7b-8bb5-72f4ba827310"), "NZ-AK", "Auckland", null },
                    { new Guid("fd2a8ecc-d7b4-45f6-9a83-9c74c69af001"), "NZ-WK", "Waikato", "https://example.com/images/waikato.jpg" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Difficulty",
                keyColumn: "Id",
                keyValue: new Guid("0dc4c3e5-fc4b-4715-ab38-536281809af8"));

            migrationBuilder.DeleteData(
                table: "Difficulty",
                keyColumn: "Id",
                keyValue: new Guid("45028e37-81bf-4de1-adff-b546d6404db7"));

            migrationBuilder.DeleteData(
                table: "Difficulty",
                keyColumn: "Id",
                keyValue: new Guid("e4602229-c350-4a32-b73e-099f5dc2c2e0"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("1a4fc687-cc15-4cce-9e13-1f189fd97db3"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("6f59dc9c-5e80-458d-8480-fcff41cbb2f8"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("a3c4c2e1-9f72-4d91-bd2b-91c9841b8e11"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("c89fe851-3c4d-4b7b-8bb5-72f4ba827310"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("fd2a8ecc-d7b4-45f6-9a83-9c74c69af001"));
        }
    }
}
