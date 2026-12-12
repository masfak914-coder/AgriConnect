using AgriConnect.Shared;
using AgriConnect.Admin.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Admin.Api.Controllers;

public class AuthController : ApiControllerBase
{
    [HttpPost("/login")]
    public async Task<IResult> PostLogin([FromBody] Credentials input, [FromServices] AppDbContext db)
    {
        var email = (input.Email ?? "").Trim().ToLowerInvariant();
        var a = await db.Accounts.SingleOrDefaultAsync(x => x.Email == email);
        if (a == null || !a.Active || new PasswordHasher<Account>().VerifyHashedPassword(a, a.PasswordHash, input.Password ?? "") == PasswordVerificationResult.Failed)
            return Results.Json(new ErrorMessage("Invalid credentials or inactive account."), statusCode:401);
        return Results.Ok(a);
    }

    [HttpPost("/register")]
    public async Task<IResult> PostRegister([FromBody] Registration input, [FromServices] AppDbContext db)
    {
        var email = (input.Email ?? "").Trim().ToLowerInvariant();
        if (!new EmailAddressAttribute().IsValid(email) || email.Length>200 || string.IsNullOrWhiteSpace(input.Name) || input.Name.Length>100 || input.Password == null || input.Password.Length<8 || input.Password.Length>128 || !new[]
        {
            "Farmer",
            "Supplier"
        }.Contains(input.Role))return Bad("Valid name, email, password (8–128 characters) and role required.");
        if (!Regions.All.Contains(input.Region)) return Bad("Select a valid district.");
        if (await db.Accounts.AnyAsync(x => x.Email == email))
            return Bad("Email already registered.");
        var a = new Account
        {
            Email = email,
            Name = input.Name,
            Role = input.Role,
            Region = input.Region
        };
        a.PasswordHash = new PasswordHasher<Account>().HashPassword(a, input.Password);
        db.Add(a);
        await db.SaveChangesAsync();
        return Results.Ok(a);
    }

    [HttpGet("/me")]
    public async Task<IResult> GetMe([FromServices] AppDbContext db)
    {
        var c = HttpContext;
        var a = Who(c);
        var x = await db.Accounts.AsNoTracking().SingleOrDefaultAsync(y => y.Email == a.Email && y.Role == a.Role && y.Active);
        return x == null?Deny():Results.Ok(x);
    }
}
