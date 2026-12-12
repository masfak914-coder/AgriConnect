using AgriConnect.Shared;
using AgriConnect.Supplier.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Supplier.Api.Controllers;

public class QuotesController : ApiControllerBase
{
    [HttpGet("/quotes/{id:int}")]
    public async Task<IResult> GetQuotesById([FromRoute] int id, [FromServices] AppDbContext db, [FromServices] ServiceClient api)
    {
        var c = HttpContext;
        if (!Is(c, "Farmer", "Officer", "Admin", "Supplier"))
            return Deny();
        var a = Who(c);
        if (a.Role is "Farmer" or "Officer")
            await api.Get<SupplyRequest>("Farmer", $"requests/{id}", a);
        var q = db.Quotes.AsNoTracking().Where(x => x.RequestId == id);
        if (a.Role == "Supplier")
            q = q.Where(x => x.Supplier == a.Email);
        return Results.Ok(await q.OrderBy(x => x.UnitPrice).ToListAsync());
    }

    [HttpGet("/quotes")]
    public async Task<IResult> GetQuotes([FromServices] AppDbContext db)
    {
        var c = HttpContext;
        if (!Is(c, "Supplier", "Admin"))
            return Deny();
        var a = Who(c);
        return Results.Ok(await db.Quotes.AsNoTracking().Where(x => a.Role == "Admin" || x.Supplier == a.Email).ToListAsync());
    }

    [HttpPost("/quotes")]
    public async Task<IResult> PostQuotes([FromBody] Quote input, [FromServices] AppDbContext db, [FromServices] ServiceClient api)
    {
        var c = HttpContext;
        if (!Is(c, "Supplier"))
            return Deny();
        if (!Valid(input) || input.DeliveryDate.Date<DateTime.Today)
            return Bad("Invalid quotation or delivery date.");
        var a = Who(c);
        var req = await api.Get<SupplyRequest>("Farmer", $"requests/{input.RequestId}", a);
        if (req.Status != "Pending")
            return Bad("Only pending requests accept quotations.");
        var stock = await db.Inventory.SingleOrDefaultAsync(x => x.Supplier == a.Email && x.Item == req.Item);
        if (stock == null || stock.Stock<input.Stock || input.Stock<req.Quantity)
            return Bad("Add matching inventory with sufficient stock first.");
        if (await db.Quotes.AnyAsync(x => x.RequestId == req.Id && x.Supplier == a.Email))
            return Bad("A quotation already exists for this request.");
        var q = new Quote
        {
            RequestId = req.Id,
            Supplier = a.Email,
            Stock = input.Stock,
            UnitPrice = input.UnitPrice,
            DeliveryDate = input.DeliveryDate.Date
        };
        db.Add(q);
        await db.SaveChangesAsync();
        return Results.Ok(q);
    }
}
