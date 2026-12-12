using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using AgriConnect.Officer.Api.Data;

#nullable disable
namespace AgriConnect.Officer.Api.Migrations;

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
        modelBuilder.Entity("AgriConnect.Shared.Decision", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
            b.Property<int>("RequestId")
                .HasColumnType("int");
            b.Property<string>("Officer")
                .IsRequired()
                .HasColumnType("nvarchar(max)");
            b.Property<bool>("Approved")
                .HasColumnType("bit");
            b.Property<string>("Notes")
                .IsRequired()
                .HasMaxLength(500)
                .HasColumnType("nvarchar(500)");
            b.Property<DateTime>("Created")
                .HasColumnType("datetime2");
            b.HasKey("Id");
            b.HasIndex("RequestId").IsUnique();
            b.ToTable("Decisions");
        });

        modelBuilder.Entity("AgriConnect.Shared.Recommendation", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
            b.Property<string>("Officer")
                .IsRequired()
                .HasColumnType("nvarchar(max)");
            b.Property<string>("Title")
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnType("nvarchar(100)");
            b.Property<string>("Advice")
                .IsRequired()
                .HasMaxLength(1000)
                .HasColumnType("nvarchar(1000)");
            b.HasKey("Id");
            b.ToTable("Recommendations");
        });
    }
}
