using AgriConnect.Shared;
using AgriConnect.Supplier.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Supplier.Api.Controllers;

public class HealthController : ApiControllerBase
{
    [HttpGet("/health")]
    public async Task<IResult> GetHealth([FromServices] AppDbContext db)
    {
        if (!await db.Database.CanConnectAsync())
            return Results.Json(new { service = "Supplier", status = "database unavailable" }, statusCode: 503);
        return Results.Ok(new { service = "Supplier", status = "ready" });
    }
}
