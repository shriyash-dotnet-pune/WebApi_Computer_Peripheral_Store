using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebApi_Computer_Peripheral_Store.Migrations
{
    /// <inheritdoc />
    public partial class SecondCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Peripherals",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Peripherals",
                keyColumn: "Id",
                keyValue: 2);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Peripherals",
                columns: new[] { "Id", "AddedDate", "Category", "Name", "Price", "QuantityInStock" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 10, 15, 12, 12, 52, 546, DateTimeKind.Utc).AddTicks(643), "Keyboard", "Standard Keyboard", 19.99m, 25 },
                    { 2, new DateTime(2025, 10, 15, 12, 12, 52, 546, DateTimeKind.Utc).AddTicks(786), "Mouse", "Optical Mouse", 9.99m, 40 }
                });
        }
    }
}
