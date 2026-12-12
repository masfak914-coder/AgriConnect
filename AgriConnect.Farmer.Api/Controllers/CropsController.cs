using AgriConnect.Shared;
using AgriConnect.Farmer.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Farmer.Api.Controllers;

public class CropsController : ApiControllerBase
{
    [HttpGet("/crops")]
    public async Task<IResult> GetCrops([FromServices] AppDbContext db)
    {
        var crops = await db.Crops.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync();
        if (Who(HttpContext).Role == "Guest") foreach (var crop in crops) crop.Farmer = "";
        return Results.Ok(crops);
    }

    [HttpPost("/crops")]
    public async Task<IResult> PostCrops([FromBody] Crop input, [FromServices] AppDbContext db)
    {
        var c = HttpContext;
        if (!Is(c, "Farmer"))
            return Deny();
        if (!Valid(input))
            return Bad("Invalid crop details.");
        var x = new Crop
        {
            Farmer = Who(c).Email,
            Name = input.Name,
            Quantity = input.Quantity,
            Price = input.Price,
            Contact = input.Contact
        };
        db.Add(x);
        await db.SaveChangesAsync();
        return Results.Ok(x);
    }

    [HttpDelete("/crops/{id:int}")]
    public async Task<IResult> DeleteCropsById([FromRoute] int id, [FromServices] AppDbContext db)
    {
        var c = HttpContext;
        if (!Is(c, "Farmer"))
            return Deny();
        var x = await db.Crops.FindAsync(id);
        if (x == null)
            return Results.NotFound();
        if (x.Farmer != Who(c).Email)
            return Deny();
        db.Remove(x);
        await db.SaveChangesAsync();
        return Results.Ok(x);
    }
}
