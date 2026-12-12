using AgriConnect.Shared;
using AgriConnect.Farmer.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.Farmer.Api.Controllers;

public class PaymentsController : ApiControllerBase
{
    private static IQueryable<Payment> VisiblePayments(AppDbContext db, Actor actor)
    {
        var payments = db.Payments.AsNoTracking();
        if (actor.Role == "Farmer") return payments.Where(p => p.Farmer == actor.Email);
        if (actor.Role == "Supplier") return payments.Where(p => db.Requests.Any(r => r.Id == p.RequestId && r.Supplier == actor.Email && r.Status == "Confirmed"));
        return payments; // Admin only; callers check roles first.
    }

    [HttpGet("/payments")]
    public async Task<IResult> GetPayments([FromServices] AppDbContext db, [FromServices] ServiceClient api)
    {
        if (!Is(HttpContext, "Farmer", "Supplier", "Admin")) return Deny();
        var actor = Who(HttpContext);
        await api.Get<Account>("Admin", "me", actor);
        return Results.Ok(await VisiblePayments(db, actor).OrderByDescending(p => p.Id).ToListAsync());
    }

    [HttpGet("/payments/{id:int}")]
    public async Task<IResult> GetPayment(int id, [FromServices] AppDbContext db, [FromServices] ServiceClient api)
    {
        if (!Is(HttpContext, "Farmer", "Supplier", "Admin")) return Deny();
        var actor = Who(HttpContext);
        await api.Get<Account>("Admin", "me", actor);
        var payment = await VisiblePayments(db, actor).SingleOrDefaultAsync(p => p.Id == id);
        return payment == null ? Results.NotFound() : Results.Ok(payment);
    }

    [HttpPost("/payments")]
    public async Task<IResult> CreatePayment([FromBody] PaymentSelection input, [FromServices] AppDbContext db, [FromServices] ServiceClient api)
    {
        if (!Is(HttpContext, "Farmer")) return Deny();
        var actor = Who(HttpContext);
        await api.Get<Account>("Admin", "me", actor);
        if (input.PaymentMethod is not ("COD" or "OnlineDemo")) return Bad("Choose Cash on Delivery or Online Demo.");
        var order = await db.Requests.FindAsync(input.RequestId);
        if (order == null) return Results.NotFound();
        if (order.Farmer != actor.Email) return Deny();
        if (order.Status != "Confirmed" || order.Total is null || order.Total <= 0 || order.SelectedQuoteId == null || string.IsNullOrWhiteSpace(order.Supplier))
            return Bad("Confirm an approved quotation before selecting payment.");

        // A retry returns the original transaction, not a second payment.
        var existing = await db.Payments.AsNoTracking().SingleOrDefaultAsync(p => p.RequestId == order.Id);
        if (existing != null)
            return existing.PaymentMethod == input.PaymentMethod ? Results.Ok(existing) : Bad("A payment method has already been selected for this order.");
        if (order.DeliveryStatus != "Not dispatched") return Bad("Select payment before dispatch. Existing delivered orders are not changed.");

        var now = DateTime.UtcNow;
        var online = input.PaymentMethod == "OnlineDemo";
        var payment = new Payment
        {
            RequestId = order.Id,
            Farmer = actor.Email,
            Amount = order.Total.Value, // Never trust a total supplied by the browser.
            PaymentMethod = input.PaymentMethod,
            PaymentStatus = online ? "Paid" : "Pending",
            TransactionId = "DEMO-" + Guid.NewGuid().ToString("N").ToUpperInvariant(),
            CreatedAt = now,
            PaymentDate = online ? now : null,
            IsDemo = true
        };
        db.Payments.Add(payment);
        // The unique RequestId index also protects against simultaneous duplicate submissions.
        await db.SaveChangesAsync();
        return Results.Ok(payment);
    }

    [HttpPost("/payments/{id:int}/confirm")]
    public async Task<IResult> ConfirmCash(int id, [FromServices] AppDbContext db, [FromServices] ServiceClient api)
    {
        if (!Is(HttpContext, "Supplier")) return Deny();
        var actor = Who(HttpContext);
        await api.Get<Account>("Admin", "me", actor);
        var payment = await db.Payments.FindAsync(id);
        if (payment == null) return Results.NotFound();
        var order = await db.Requests.FindAsync(payment.RequestId);
        if (order == null || order.Supplier != actor.Email || order.Status != "Confirmed") return Deny();
        if (payment.PaymentMethod != "COD") return Bad("Only Cash on Delivery can be confirmed by a supplier.");
        if (order.DeliveryStatus != "Delivered") return Bad("Mark the order delivered before confirming cash collection.");
        if (payment.PaymentStatus == "Paid") return Results.Ok(payment);
        payment.PaymentStatus = "Paid";
        payment.PaymentDate = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return Results.Ok(payment);
    }
}
