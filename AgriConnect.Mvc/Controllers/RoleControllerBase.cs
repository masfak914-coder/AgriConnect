using AgriConnect.Shared;
using AgriConnect.Mvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
namespace AgriConnect.Mvc.Controllers;
[Authorize]
public abstract class RoleControllerBase(ServiceClient api) : Controller
{
    protected Actor Current => new(User.Identity!.Name!, User.FindFirstValue(ClaimTypes.Role)!);
    protected async Task<IActionResult> Save<T>(string service, string path, object input, string message)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Check the entered values and try again.";
            return RedirectToAction("Dashboard", "Home");
        }
        try
        {
            await api.Post<T>(service, path, Current, input);
            TempData["Message"] = message;
        }
        catch (ServiceException e)
        {
            TempData["Error"] = e.Message;
        }
        return RedirectToAction("Dashboard", "Home");
    }
}
