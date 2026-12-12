using AgriConnect.Shared;
using AgriConnect.Mvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
namespace AgriConnect.Mvc.Controllers;
[Authorize(Roles = "Officer")]
public class OfficerController(ServiceClient api) : RoleControllerBase(api)
{
    [HttpPost]
    public Task<IActionResult> ReviewRequest(int id, bool approved, string notes) => Save<Decision>("Officer", $"decisions/{id}", new Review(approved, notes), "Compliance review saved.");
    [HttpPost]
    public Task<IActionResult> PublishAdvice(Recommendation input) => Save<Recommendation>("Officer", "recommendations", input, "Recommendation published.");
}
