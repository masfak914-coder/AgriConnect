using AgriConnect.Shared;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.Officer.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Decision> Decisions => Set<Decision>();
    public DbSet<Recommendation> Recommendations => Set<Recommendation>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Decision>().HasIndex(x=>x.RequestId).IsUnique();
    }
}
