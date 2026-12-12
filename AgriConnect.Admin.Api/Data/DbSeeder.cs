using AgriConnect.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.Admin.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();

        foreach (var role in new[] { "Farmer", "Supplier", "Officer", "Admin" })
        {
            var email = role.ToLowerInvariant() + "@agriconnect.local";
            if (await db.Accounts.AnyAsync(x => x.Email == email))
                continue;
            var account = new Account { Email = email, Name = "Demo " + role, Role = role };
            account.PasswordHash = new PasswordHasher<Account>().HashPassword(account, "Demo@1234");
            db.Accounts.Add(account);
        }
        await db.SaveChangesAsync();
    }
}
