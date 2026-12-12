using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using AgriConnect.Supplier.Api.Data;

#nullable disable
namespace AgriConnect.Supplier.Api.Migrations;

public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Reservations",
            columns: table => new
            {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestId = table.Column<int>(type: "int", nullable: false),
                    QuoteId = table.Column<int>(type: "int", nullable: false),
                    Supplier = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_Reservations", x => x.Id));

        migrationBuilder.CreateIndex(name: "IX_Reservations_RequestId", table: "Reservations", column: "RequestId", unique: true);

        migrationBuilder.CreateTable(
            name: "Inventory",
            columns: table => new
            {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Supplier = table.Column<string>(type: "nvarchar(200)", nullable: false, maxLength: 200),
                    Item = table.Column<string>(type: "nvarchar(100)", nullable: false, maxLength: 100),
                    Stock = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false, precision: 18, scale: 2)
            },
            constraints: table => table.PrimaryKey("PK_Inventory", x => x.Id));

        migrationBuilder.CreateIndex(name: "IX_Inventory_Supplier_Item", table: "Inventory", columns: new[] { "Supplier", "Item" }, unique: true);

        migrationBuilder.CreateTable(
            name: "Quotes",
            columns: table => new
            {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestId = table.Column<int>(type: "int", nullable: false),
                    Supplier = table.Column<string>(type: "nvarchar(200)", nullable: false, maxLength: 200),
                    Stock = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false, precision: 18, scale: 2),
                    DeliveryDate = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_Quotes", x => x.Id));

        migrationBuilder.CreateIndex(name: "IX_Quotes_RequestId_Supplier", table: "Quotes", columns: new[] { "RequestId", "Supplier" }, unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Reservations");
        migrationBuilder.DropTable(name: "Inventory");
        migrationBuilder.DropTable(name: "Quotes");
    }
}
