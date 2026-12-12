using AgriConnect.Shared;
using AgriConnect.Admin.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Admin.Api.Controllers;

public class AccountsController : ApiControllerBase
{
    [HttpGet("/accounts")]
    public async Task<IResult> GetAccounts([FromServices] AppDbContext db)
    {
        var c = HttpContext;
        if (!Is(c, "Admin"))
            return Deny();
        return Results.Ok(await db.Accounts.AsNoTracking().OrderBy(x => x.Id).ToListAsync());
    }

    [HttpGet("/officers/{region}")]
    public async Task<IResult> Officers(string region, [FromServices] AppDbContext db)
    {
        if (!Is(HttpContext, "Farmer", "Admin", "Officer")) return Deny();
        return Results.Ok(await db.Accounts.AsNoTracking().Where(x => x.Active && x.Role == "Officer" && x.Region == region).OrderBy(x => x.Id).Select(x => x.Email).ToListAsync());
    }

    [HttpPost("/accounts/{id:int}/region")]
    public async Task<IResult> ChangeRegion(int id, [FromBody] RegionChange input, [FromServices] AppDbContext db)
    {
        if (!Is(HttpContext, "Admin")) return Deny();
        if (!Regions.All.Contains(input.Region)) return Bad("Select a valid district.");
        var account = await db.Accounts.FindAsync(id);
        if (account == null) return Results.NotFound();
        account.Region = input.Region;
        await db.SaveChangesAsync();
        return Results.Ok(account);
    }

    [HttpPost("/accounts/{id:int}/status")]
    public async Task<IResult> PostAccountsByIdStatus([FromRoute] int id, [FromBody] AccountStatus input, [FromServices] AppDbContext db)
    {
        var c = HttpContext;
        if (!Is(c, "Admin"))
            return Deny();
        var x = await db.Accounts.FindAsync(id);
        if (x == null)
            return Results.NotFound();
        if (x.Email == Who(c).Email)
            return Bad("Cannot deactivate your own account.");
        x.Active = input.Active;
        await db.SaveChangesAsync();
        return Results.Ok(x);
    }
}
