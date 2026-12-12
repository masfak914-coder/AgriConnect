using AgriConnect.Shared;
using AgriConnect.Farmer.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Farmer.Api.Controllers;

public class RequestsController : ApiControllerBase
{
    [HttpGet("/requests")]
    public async Task<IResult> GetRequests([FromServices] AppDbContext db, [FromServices] ServiceClient api)
    {
        var c = HttpContext;
        if (!Is(c, "Farmer", "Supplier", "Officer", "Admin"))
            return Deny();
        var a = Who(c);
        var q = db.Requests.AsNoTracking();
        if (a.Role == "Farmer")
            q = q.Where(x => x.Farmer == a.Email);
        if (a.Role is "Supplier" or "Officer")
        {
            var account = await api.Get<Account>("Admin", "me", a);
            if (a.Role == "Supplier") q = q.Where(x => (x.Region == account.Region && (x.Status == "Pending" || x.Status == "Approved")) || x.Supplier == a.Email);
            else q = q.Where(x => x.AssignedOfficer == a.Email || (x.AssignedOfficer == null && x.Region == account.Region));
        }
        return Results.Ok(await q.OrderByDescending(x => x.Id).ToListAsync());
    }

    [HttpGet("/requests/{id:int}")]
    public async Task<IResult> GetRequestsById([FromRoute] int id, [FromServices] AppDbContext db, [FromServices] ServiceClient api)
    {
        var c = HttpContext;
        if (!Is(c, "Farmer", "Supplier", "Officer", "Admin"))
            return Deny();
        var x = await db.Requests.FindAsync(id);
        if (x == null)
            return Results.NotFound();
        if (Who(c).Role == "Farmer" && x.Farmer != Who(c).Email)
            return Deny();
        var actor = Who(c);
        if (actor.Role is "Supplier" or "Officer")
        {
            var account = await api.Get<Account>("Admin", "me", actor);
            if (actor.Role == "Supplier" && x.Supplier != actor.Email && (x.Region != account.Region || (x.Status != "Pending" && x.Status != "Approved"))) return Deny();
            if (actor.Role == "Officer" && x.AssignedOfficer != actor.Email && (x.AssignedOfficer != null || x.Region != account.Region)) return Deny();
        }
        return Results.Ok(x);
    }

    [HttpPost("/requests")]
    public async Task<IResult> PostRequests([FromBody] SupplyRequest input, [FromServices] AppDbContext db, [FromServices] ServiceClient api)
    {
        var c = HttpContext;
        if (!Is(c, "Farmer"))
            return Deny();
        if (!Valid(input) || input.PreferredDate.Date<DateTime.Today)
            return Bad("Enter valid item, quantity, location and a future delivery date.");
        if (!Regions.All.Contains(input.Region)) return Bad("Select a valid delivery district.");
        var officers = await api.Get<List<string>>("Admin", "officers/" + Uri.EscapeDataString(input.Region), Who(c));
        var x = new SupplyRequest
        {
            Farmer = Who(c).Email,
            Item = input.Item.Trim(),
            Quantity = input.Quantity,
            Location = input.Location.Trim(),
            Region = input.Region,
            AssignedOfficer = officers.FirstOrDefault(),
            PreferredDate = input.PreferredDate.Date
        };
        db.Add(x);
        await db.SaveChangesAsync();
        return Results.Ok(x);
    }

    [HttpPost("/requests/{id:int}/assign")]
    public async Task<IResult> Assign(int id, [FromBody] OfficerAssignment input, [FromServices] AppDbContext db, [FromServices] ServiceClient api)
    {
        if (!Is(HttpContext, "Admin")) return Deny();
        var request = await db.Requests.FindAsync(id);
        if (request == null) return Results.NotFound();
        if (request.Status != "Pending") return Bad("Only pending requests can be assigned.");
        var officers = await api.Get<List<string>>("Admin", "officers/" + Uri.EscapeDataString(request.Region), Who(HttpContext));
        if (!officers.Contains(input.Email)) return Bad("Choose an active officer in the delivery district.");
        request.AssignedOfficer = input.Email;
        await db.SaveChangesAsync();
        return Results.Ok(request);
    }

    [HttpPost("/requests/{id:int}/review")]
    public async Task<IResult> PostRequestsByIdReview([FromRoute] int id, [FromBody] Review input, [FromServices] AppDbContext db, [FromServices] ServiceClient api)
    {
        var c = HttpContext;
        if (!Is(c, "Officer"))
            return Deny();
        var x = await db.Requests.FindAsync(id);
        if (x == null)
            return Results.NotFound();
        var actor = Who(c);
        var officer = await api.Get<Account>("Admin", "me", actor);
        if (x.AssignedOfficer != actor.Email && (x.AssignedOfficer != null || x.Region != officer.Region)) return Deny();
        var wanted = input.Approved?"Approved":"Rejected";
        if (x.Status == wanted)
            return Results.Ok(x);
        if (x.Status != "Pending")
            return Bad("Request has already been reviewed.");
        if (string.IsNullOrWhiteSpace(input.Notes) || input.Notes.Length>500)
            return Bad("Review notes are required (max 500). ");
        var quotes = await api.Get<List<Quote>>("Supplier", $"quotes/{id}", Who(c));
        if (input.Approved && !quotes.Any(q => q.Stock >= x.Quantity))
            return Bad("A sufficient quotation is required before approval.");
        x.AssignedOfficer = actor.Email;
        x.Status = wanted;
        await db.SaveChangesAsync();
        return Results.Ok(x);
    }

    [HttpPost("/requests/{id:int}/confirm")]
    public async Task<IResult> PostRequestsByIdConfirm([FromRoute] int id, [FromBody] Selection input, [FromServices] AppDbContext db, [FromServices] ServiceClient api)
    {
        var c = HttpContext;
        if (!Is(c, "Farmer"))
            return Deny();
        var x = await db.Requests.FindAsync(id);
        if (x == null)
            return Results.NotFound();
        if (x.Farmer != Who(c).Email)
            return Deny();
        if (x.Status == "Confirmed" && x.SelectedQuoteId == input.QuoteId)
            return Results.Ok(x);
        if (x.Status != "Approved")
            return Bad("Officer approval is required.");
        var quotes = await api.Get<List<Quote>>("Supplier", $"quotes/{id}", Who(c));
        var q = quotes.SingleOrDefault(y => y.Id == input.QuoteId);
        if (q == null || q.Stock<x.Quantity)
            return Bad("Choose a valid quotation with sufficient stock.");
        await api.Post<Reservation>("Supplier", $"reservations/{id}", Who(c), input);
        x.SelectedQuoteId = q.Id;
        x.Supplier = q.Supplier;
        x.Total = q.UnitPrice*x.Quantity;
        x.Status = "Confirmed";
        await db.SaveChangesAsync();
        return Results.Ok(x);
    }

    [HttpPost("/requests/{id:int}/delivery")]
    public async Task<IResult> PostRequestsByIdDelivery([FromRoute] int id, [FromBody] Delivery input, [FromServices] AppDbContext db)
    {
        var c = HttpContext;
        if (!Is(c, "Supplier"))
            return Deny();
        var x = await db.Requests.FindAsync(id);
        if (x == null)
            return Results.NotFound();
        if (x.Supplier != Who(c).Email || x.Status != "Confirmed")
            return Deny();
        if (!((x.DeliveryStatus == "Not dispatched" && input.Status == "Dispatched") || (x.DeliveryStatus == "Dispatched" && input.Status == "Delivered")))
            return Bad("Use the next delivery status.");
        if (input.Status == "Dispatched" && !await db.Payments.AnyAsync(p => p.RequestId == id && (p.PaymentMethod == "COD" || p.PaymentStatus == "Paid")))
            return Bad("The farmer must select a payment method before dispatch.");
        x.DeliveryStatus = input.Status;
        await db.SaveChangesAsync();
        return Results.Ok(x);
    }
}
