using AgriConnect.Shared;
using AgriConnect.Officer.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Officer.Api.Controllers;

public class HealthController : ApiControllerBase
{
    [HttpGet("/health")]
    public async Task<IResult> GetHealth([FromServices] AppDbContext db)
    {
        if (!await db.Database.CanConnectAsync())
            return Results.Json(new { service = "Officer", status = "database unavailable" }, statusCode: 503);
        return Results.Ok(new { service = "Officer", status = "ready" });
    }
}
