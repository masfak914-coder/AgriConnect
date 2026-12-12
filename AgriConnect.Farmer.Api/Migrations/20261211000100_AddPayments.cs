using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using AgriConnect.Farmer.Api.Data;

namespace AgriConnect.Farmer.Api.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261211000100_AddPayments")]
public class AddPayments : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Payments",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                RequestId = table.Column<int>(type: "int", nullable: false),
                Farmer = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                PaymentMethod = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                PaymentStatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                TransactionId = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                IsDemo = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Payments", x => x.Id);
                table.ForeignKey("FK_Payments_Requests_RequestId", x => x.RequestId, "Requests", "Id", onDelete: ReferentialAction.Restrict);
            });
        migrationBuilder.CreateIndex("IX_Payments_RequestId", "Payments", "RequestId", unique: true);
        migrationBuilder.CreateIndex("IX_Payments_TransactionId", "Payments", "TransactionId", unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.DropTable("Payments");
    protected override void BuildTargetModel(ModelBuilder modelBuilder) => PaymentModel.Build(modelBuilder);
}

internal static class PaymentModel
{
    internal static void Build(ModelBuilder modelBuilder)
    {
        RegionalModel.Build(modelBuilder);
        modelBuilder.Entity("AgriConnect.Shared.Payment", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
            b.Property<int>("RequestId").HasColumnType("int");
            b.Property<string>("Farmer").IsRequired().HasMaxLength(200).HasColumnType("nvarchar(200)");
            b.Property<decimal>("Amount").HasPrecision(18,2).HasColumnType("decimal(18,2)");
            b.Property<string>("PaymentMethod").IsRequired().HasMaxLength(20).HasColumnType("nvarchar(20)");
            b.Property<string>("PaymentStatus").IsRequired().IsConcurrencyToken().HasMaxLength(20).HasColumnType("nvarchar(20)");
            b.Property<string>("TransactionId").IsRequired().HasMaxLength(60).HasColumnType("nvarchar(60)");
            b.Property<DateTime>("CreatedAt").HasColumnType("datetime2");
            b.Property<DateTime?>("PaymentDate").HasColumnType("datetime2");
            b.Property<bool>("IsDemo").HasColumnType("bit");
            b.HasKey("Id");
            b.HasIndex("RequestId").IsUnique();
            b.HasIndex("TransactionId").IsUnique();
            b.ToTable("Payments");
        });
        modelBuilder.Entity("AgriConnect.Shared.Payment", b =>
        {
            b.HasOne("AgriConnect.Shared.SupplyRequest", null).WithMany().HasForeignKey("RequestId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        });
    }
}
