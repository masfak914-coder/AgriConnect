using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AgriConnect.Supplier.Api.Data;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var directory = Directory.GetCurrentDirectory();
        if (!File.Exists(Path.Combine(directory, "AgriConnect.Supplier.Api.csproj")))
            directory = Path.Combine(directory, "AgriConnect.Supplier.Api");
        if (!File.Exists(Path.Combine(directory, "appsettings.json")))
            directory = AppContext.BaseDirectory;
        var config = new ConfigurationBuilder()
            .SetBasePath(directory)
            .AddJsonFile("appsettings.json")
            .AddEnvironmentVariables()
            .Build();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(config.GetConnectionString("DefaultConnection"))
            .Options;
        return new AppDbContext(options);
    }
}
