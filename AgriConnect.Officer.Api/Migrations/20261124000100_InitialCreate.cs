using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using AgriConnect.Officer.Api.Data;

#nullable disable
namespace AgriConnect.Officer.Api.Migrations;

public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Decisions",
            columns: table => new
            {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestId = table.Column<int>(type: "int", nullable: false),
                    Officer = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Approved = table.Column<bool>(type: "bit", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", nullable: false, maxLength: 500),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_Decisions", x => x.Id));

        migrationBuilder.CreateIndex(name: "IX_Decisions_RequestId", table: "Decisions", column: "RequestId", unique: true);

        migrationBuilder.CreateTable(
            name: "Recommendations",
            columns: table => new
            {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Officer = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(100)", nullable: false, maxLength: 100),
                    Advice = table.Column<string>(type: "nvarchar(1000)", nullable: false, maxLength: 1000)
            },
            constraints: table => table.PrimaryKey("PK_Recommendations", x => x.Id));
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Decisions");
        migrationBuilder.DropTable(name: "Recommendations");
    }
}
