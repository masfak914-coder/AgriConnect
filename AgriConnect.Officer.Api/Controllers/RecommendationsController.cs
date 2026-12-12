using AgriConnect.Shared;
using AgriConnect.Officer.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Officer.Api.Controllers;

public class RecommendationsController : ApiControllerBase
{
    [HttpGet("/recommendations")]
    public async Task<IResult> GetRecommendations([FromServices] AppDbContext db)
    {
        return Results.Ok(await db.Recommendations.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync());
    }

    [HttpPost("/recommendations")]
    public async Task<IResult> PostRecommendations([FromBody] Recommendation input, [FromServices] AppDbContext db)
    {
        var c = HttpContext;
        if (!Is(c, "Officer"))
            return Deny();
        if (!Valid(input))
            return Bad("Invalid recommendation.");
        var x = new Recommendation
        {
            Officer = Who(c).Email,
            Title = input.Title,
            Advice = input.Advice
        };
        db.Add(x);
        await db.SaveChangesAsync();
        return Results.Ok(x);
    }
}
