using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebApi_Computer_Peripheral_Store.Migrations
{
    /// <inheritdoc />
    public partial class InitailCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Peripherals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    QuantityInStock = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AddedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Peripherals", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Peripherals",
                columns: new[] { "Id", "AddedDate", "Category", "Name", "Price", "QuantityInStock" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 10, 15, 12, 12, 52, 546, DateTimeKind.Utc).AddTicks(643), "Keyboard", "Standard Keyboard", 19.99m, 25 },
                    { 2, new DateTime(2025, 10, 15, 12, 12, 52, 546, DateTimeKind.Utc).AddTicks(786), "Mouse", "Optical Mouse", 9.99m, 40 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Peripherals");
        }
    }
}
