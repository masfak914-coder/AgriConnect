using AgriConnect.Shared;
using AgriConnect.Supplier.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Supplier.Api.Controllers;

public class InventoryController : ApiControllerBase
{
    [HttpGet("/inventory")]
    public async Task<IResult> GetInventory([FromServices] AppDbContext db)
    {
        var c = HttpContext;
        if (!Is(c, "Supplier", "Admin"))
            return Deny();
        var a = Who(c);
        return Results.Ok(await db.Inventory.AsNoTracking().Where(x => a.Role == "Admin" || x.Supplier == a.Email).ToListAsync());
    }

    [HttpPost("/inventory")]
    public async Task<IResult> PostInventory([FromBody] Inventory input, [FromServices] AppDbContext db)
    {
        var c = HttpContext;
        if (!Is(c, "Supplier"))
            return Deny();
        if (!Valid(input))
            return Bad("Invalid inventory data.");
        var a = Who(c);
        var item = input.Item.Trim();
        var x = await db.Inventory.SingleOrDefaultAsync(y => y.Supplier == a.Email && y.Item == item);
        if (x == null)
        {
            x = new Inventory
            {
                Supplier = a.Email,
                Item = item
            };
            db.Add(x);
        }
        x.Stock = input.Stock;
        x.Price = input.Price;
        await db.SaveChangesAsync();
        return Results.Ok(x);
    }
}
