using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using AgriConnect.Farmer.Api.Data;

#nullable disable
namespace AgriConnect.Farmer.Api.Migrations;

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
        modelBuilder.Entity("AgriConnect.Shared.SupplyRequest", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
            b.Property<string>("Farmer")
                .IsRequired()
                .HasColumnType("nvarchar(max)");
            b.Property<string>("Item")
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnType("nvarchar(100)");
            b.Property<int>("Quantity")
                .HasColumnType("int");
            b.Property<string>("Location")
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnType("nvarchar(200)");
            b.Property<DateTime>("PreferredDate")
                .HasColumnType("datetime2");
            b.Property<string>("Status")
                .IsRequired()
                .IsConcurrencyToken()
                .HasColumnType("nvarchar(max)");
            b.Property<int?>("SelectedQuoteId")
                .HasColumnType("int");
            b.Property<string>("Supplier")
                .HasColumnType("nvarchar(max)");
            b.Property<decimal?>("Total")
                .HasPrecision(18, 2)
                .HasColumnType("decimal(18,2)");
            b.Property<string>("DeliveryStatus")
                .IsRequired()
                .IsConcurrencyToken()
                .HasColumnType("nvarchar(max)");
            b.HasKey("Id");
            b.ToTable("Requests");
        });

        modelBuilder.Entity("AgriConnect.Shared.Crop", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
            b.Property<string>("Farmer")
                .IsRequired()
                .HasColumnType("nvarchar(max)");
            b.Property<string>("Name")
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnType("nvarchar(100)");
            b.Property<int>("Quantity")
                .HasColumnType("int");
            b.Property<decimal>("Price")
                .HasPrecision(18, 2)
                .HasColumnType("decimal(18,2)");
            b.Property<string>("Contact")
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnType("nvarchar(100)");
            b.HasKey("Id");
            b.ToTable("Crops");
        });
    }
}
