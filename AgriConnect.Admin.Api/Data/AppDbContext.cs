using AgriConnect.Shared;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.Admin.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Account> Accounts => Set<Account>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Account>().Property(x=>x.Email).HasMaxLength(200);
        b.Entity<Account>().HasIndex(x=>x.Email).IsUnique();
    }
}
