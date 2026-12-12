using AgriConnect.Shared;
using AgriConnect.Officer.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Officer.Api.Controllers;

public class DecisionsController : ApiControllerBase
{
    [HttpGet("/decisions")]
    public async Task<IResult> GetDecisions([FromServices] AppDbContext db)
    {
        var c = HttpContext;
        if (!Is(c, "Officer", "Admin"))
            return Deny();
        var actor = Who(c);
        return Results.Ok(await db.Decisions.AsNoTracking().Where(x => actor.Role == "Admin" || x.Officer == actor.Email).OrderByDescending(x => x.Id).ToListAsync());
    }

    [HttpPost("/decisions/{id:int}")]
    public async Task<IResult> PostDecisionsById([FromRoute] int id, [FromBody] Review input, [FromServices] AppDbContext db, [FromServices] ServiceClient api)
    {
        var c = HttpContext;
        if (!Is(c, "Officer"))
            return Deny();
        if (string.IsNullOrWhiteSpace(input.Notes) || input.Notes.Length>500)
            return Bad("Enter review notes (max 500). ");
        var old = await db.Decisions.SingleOrDefaultAsync(x => x.RequestId == id);
        if (old != null)
        {
            if (old.Officer != Who(c).Email) return Deny();
            return old.Approved == input.Approved ? Results.Ok(old) : Bad("Decision already recorded.");
        }
        var a = Who(c);
        await api.Post<SupplyRequest>("Farmer", $"requests/{id}/review", a, input);
        var d = new Decision
        {
            RequestId = id,
            Officer = a.Email,
            Approved = input.Approved,
            Notes = input.Notes
        };
        db.Add(d);
        await db.SaveChangesAsync();
        return Results.Ok(d);
    }
}
