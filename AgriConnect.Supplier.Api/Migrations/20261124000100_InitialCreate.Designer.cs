using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using AgriConnect.Supplier.Api.Data;

#nullable disable
namespace AgriConnect.Supplier.Api.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261124000100_InitialCreate")]
partial class InitialCreate
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
        InitialCreateModel.Build(modelBuilder);
    }
}

// Frozen initial model: keep separate from the live AppDbContext.
internal static class InitialCreateModel
{
    internal static void Build(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "8.0.11").HasAnnotation("Relational:MaxIdentifierLength", 128);
        SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);
        modelBuilder.Entity("AgriConnect.Shared.Reservation", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
            b.Property<int>("RequestId")
                .HasColumnType("int");
            b.Property<int>("QuoteId")
                .HasColumnType("int");
            b.Property<string>("Supplier")
                .IsRequired()
                .HasColumnType("nvarchar(max)");
            b.Property<int>("Quantity")
                .HasColumnType("int");
            b.HasKey("Id");
            b.HasIndex("RequestId").IsUnique();
            b.ToTable("Reservations");
        });

        modelBuilder.Entity("AgriConnect.Shared.Inventory", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
            b.Property<string>("Supplier")
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnType("nvarchar(200)");
            b.Property<string>("Item")
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnType("nvarchar(100)");
            b.Property<int>("Stock")
                .IsConcurrencyToken()
                .HasColumnType("int");
            b.Property<decimal>("Price")
                .HasPrecision(18, 2)
                .HasColumnType("decimal(18,2)");
            b.HasKey("Id");
            b.HasIndex("Supplier", "Item").IsUnique();
            b.ToTable("Inventory");
        });

        modelBuilder.Entity("AgriConnect.Shared.Quote", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
            b.Property<int>("RequestId")
                .HasColumnType("int");
            b.Property<string>("Supplier")
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnType("nvarchar(200)");
            b.Property<int>("Stock")
                .HasColumnType("int");
            b.Property<decimal>("UnitPrice")
                .HasPrecision(18, 2)
                .HasColumnType("decimal(18,2)");
            b.Property<DateTime>("DeliveryDate")
                .HasColumnType("datetime2");
            b.HasKey("Id");
            b.HasIndex("RequestId", "Supplier").IsUnique();
            b.ToTable("Quotes");
        });
    }
}
