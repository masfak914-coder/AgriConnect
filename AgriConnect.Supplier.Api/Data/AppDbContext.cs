using AgriConnect.Shared;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.Supplier.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<Inventory> Inventory => Set<Inventory>();
    public DbSet<Quote> Quotes => Set<Quote>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Reservation>().HasIndex(x=>x.RequestId).IsUnique();
        b.Entity<Inventory>().Property(x=>x.Stock).IsConcurrencyToken();
        b.Entity<Inventory>().Property(x=>x.Supplier).HasMaxLength(200);
        b.Entity<Inventory>().Property(x=>x.Item).HasMaxLength(100);
        b.Entity<Quote>().Property(x=>x.Supplier).HasMaxLength(200);
        b.Entity<Inventory>().Property(x=>x.Price).HasPrecision(18,2);
        b.Entity<Quote>().Property(x=>x.UnitPrice).HasPrecision(18,2);
        b.Entity<Quote>().HasIndex(x=>new{x.RequestId,x.Supplier}).IsUnique();
        b.Entity<Inventory>().HasIndex(x=>new{x.Supplier,x.Item}).IsUnique();
    }
}
