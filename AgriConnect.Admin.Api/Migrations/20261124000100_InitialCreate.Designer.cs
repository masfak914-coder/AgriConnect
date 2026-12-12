using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using AgriConnect.Admin.Api.Data;

#nullable disable
namespace AgriConnect.Admin.Api.Migrations;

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
        modelBuilder.Entity("AgriConnect.Shared.Account", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
            b.Property<string>("Email")
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnType("nvarchar(200)");
            b.Property<string>("Name")
                .IsRequired()
                .HasColumnType("nvarchar(max)");
            b.Property<string>("Role")
                .IsRequired()
                .HasColumnType("nvarchar(max)");
            b.Property<bool>("Active")
                .HasColumnType("bit");
            b.Property<string>("PasswordHash")
                .IsRequired()
                .HasColumnType("nvarchar(max)");
            b.HasKey("Id");
            b.HasIndex("Email").IsUnique();
            b.ToTable("Accounts");
        });
    }
}
