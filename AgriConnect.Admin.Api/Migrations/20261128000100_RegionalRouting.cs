using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using AgriConnect.Admin.Api.Data;
namespace AgriConnect.Admin.Api.Migrations;
[DbContext(typeof(AppDbContext))]
[Migration("20261128000100_RegionalRouting")]
public class RegionalRouting : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(name: "Region", table: "Accounts", type: "nvarchar(100)", maxLength: 100, nullable: false, defaultValue: "Ampara");
        
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        
        migrationBuilder.DropColumn(name: "Region", table: "Accounts");
    }
    protected override void BuildTargetModel(ModelBuilder modelBuilder) => RegionalModel.Build(modelBuilder);
}
internal static class RegionalModel
{
    internal static void Build(ModelBuilder modelBuilder)
    {
        InitialCreateModel.Build(modelBuilder);
        modelBuilder.Entity("AgriConnect.Shared.Account", b => {
            b.Property<string>("Region").IsRequired().HasMaxLength(100).HasColumnType("nvarchar(100)");
            
        });
    }
}
