using AgriConnect.Shared;
using AgriConnect.Supplier.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Supplier.Api.Controllers;

public class ReservationsController : ApiControllerBase
{
    [HttpPost("/reservations/{id:int}")]
    public async Task<IResult> PostReservationsById([FromRoute] int id, [FromBody] Selection input, [FromServices] AppDbContext db, [FromServices] ServiceClient api)
    {
        var c = HttpContext;
        if (!Is(c, "Farmer"))
            return Deny();
        var a = Who(c);
        var req = await api.Get<SupplyRequest>("Farmer", $"requests/{id}", a);
        if (req.Farmer != a.Email)
            return Deny();
        var old = await db.Reservations.AsNoTracking().SingleOrDefaultAsync(x => x.RequestId == id);
        if (old != null)
            return old.QuoteId == input.QuoteId?Results.Ok(old):Bad("Stock is already reserved for a different quotation. Retry the original quotation.");
        if (req.Status != "Approved")
            return Bad("Officer approval is required before reservation.");
        var q = await db.Quotes.SingleOrDefaultAsync(x => x.Id == input.QuoteId && x.RequestId == id);
        if (q == null || q.Stock<req.Quantity)
            return Bad("Invalid quotation.");
        var item = await db.Inventory.SingleOrDefaultAsync(x => x.Supplier == q.Supplier && x.Item == req.Item);
        if (item == null || item.Stock<req.Quantity)
            return Bad("Supplier stock is no longer sufficient.");
        item.Stock -= req.Quantity;
        var reservation = new Reservation
        {
            RequestId = id,
            QuoteId = q.Id,
            Supplier = q.Supplier,
            Quantity = req.Quantity
        };
        db.Reservations.Add(reservation);
        await db.SaveChangesAsync();
        return Results.Ok(reservation);
    }
}
