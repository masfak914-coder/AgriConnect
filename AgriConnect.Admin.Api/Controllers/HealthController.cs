using AgriConnect.Shared;
using AgriConnect.Admin.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Admin.Api.Controllers;

public class HealthController : ApiControllerBase
{
    [HttpGet("/health")]
    public async Task<IResult> GetHealth([FromServices] AppDbContext db)
    {
        if (!await db.Database.CanConnectAsync())
            return Results.Json(new { service = "Admin", status = "database unavailable" }, statusCode: 503);
        return Results.Ok(new { service = "Admin", status = "ready" });
    }
}
