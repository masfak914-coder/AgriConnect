using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using AgriConnect.Farmer.Api.Data;
namespace AgriConnect.Farmer.Api.Migrations;
[DbContext(typeof(AppDbContext))]
[Migration("20261128000100_RegionalRouting")]
public class RegionalRouting : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(name: "Region", table: "Requests", type: "nvarchar(100)", maxLength: 100, nullable: false, defaultValue: "Ampara");
        migrationBuilder.AddColumn<string>(name: "AssignedOfficer", table: "Requests", type: "nvarchar(200)", maxLength: 200, nullable: true);
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "AssignedOfficer", table: "Requests");
        migrationBuilder.DropColumn(name: "Region", table: "Requests");
    }
    protected override void BuildTargetModel(ModelBuilder modelBuilder) => RegionalModel.Build(modelBuilder);
}
internal static class RegionalModel
{
    internal static void Build(ModelBuilder modelBuilder)
    {
        InitialCreateModel.Build(modelBuilder);
        modelBuilder.Entity("AgriConnect.Shared.SupplyRequest", b => {
            b.Property<string>("Region").IsRequired().HasMaxLength(100).HasColumnType("nvarchar(100)");
            b.Property<string>("AssignedOfficer").IsConcurrencyToken().HasMaxLength(200).HasColumnType("nvarchar(200)");
        });
    }
}
