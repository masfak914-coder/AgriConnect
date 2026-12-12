using AgriConnect.Shared;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Supplier.Api.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected static Actor Who(HttpContext c) => new(c.Request.Headers["X-Actor"].ToString(), c.Request.Headers["X-Role"].ToString());
    protected static bool Is(HttpContext c, params string[] roles) => roles.Contains(Who(c).Role) && !string.IsNullOrWhiteSpace(Who(c).Email);
    protected static IResult Bad(string message) => Results.BadRequest(new ErrorMessage(message));
    protected static IResult Deny() => Results.Json(new ErrorMessage("Access denied"), statusCode:403);
    protected static bool Valid(object model) => Validator.TryValidateObject(model, new ValidationContext(model), new List<ValidationResult>(), true);
}
