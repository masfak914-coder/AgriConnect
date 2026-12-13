
using AgriConnect.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace AgriConnect.Farmer.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<SupplyRequest> Requests => Set<SupplyRequest>();
    public DbSet<Crop> Crops => Set<Crop>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<SupplyRequest>().Property(x => x.Total).HasPrecision(18, 2);
        b.Entity<SupplyRequest>().Property(x => x.Status).IsConcurrencyToken();
        b.Entity<SupplyRequest>().Property(x => x.AssignedOfficer).IsConcurrencyToken();
        b.Entity<SupplyRequest>().Property(x => x.DeliveryStatus).IsConcurrencyToken();

        b.Entity<Crop>().Property(x => x.Price).HasPrecision(18, 2);

        b.Entity<Payment>().Property(x => x.Amount).HasPrecision(18, 2);
        b.Entity<Payment>().Property(x => x.PaymentStatus).IsConcurrencyToken();

        b.Entity<Payment>().HasIndex(x => x.RequestId).IsUnique();
        b.Entity<Payment>().HasIndex(x => x.TransactionId).IsUnique();

        b.Entity<Payment>()
            .HasOne<SupplyRequest>()
            .WithMany()
            .HasForeignKey(x => x.RequestId)
            .OnDelete(DeleteBehavior.Restrict);

        // Preserve UTC date format when reading payment records
        var utcConverter = new ValueConverter<DateTime, DateTime>(
            v => v,
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

        b.Entity<Payment>()
            .Property(x => x.CreatedAt)
            .HasConversion(utcConverter);

        b.Entity<Payment>()
            .Property(x => x.PaymentDate)
            .HasConversion(utcConverter);
    }
}
