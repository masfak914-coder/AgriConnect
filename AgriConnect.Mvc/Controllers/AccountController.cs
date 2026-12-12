using AgriConnect.Shared;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AgriConnect.Mvc.Controllers;

[Authorize]
public class AccountController(ServiceClient api) : Controller
{
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Dashboard", "Home");
        }

        return View();
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Login(string email, string password)
    {
        try
        {
            var account = await api.Post<Account>(
                "Admin", "login", new Actor("anonymous", "Guest"),
                new Credentials(email, password));

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, account.Email),
                new Claim(ClaimTypes.Role, account.Role),
                new Claim("DisplayName", account.Name)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity));

            return RedirectToAction("Dashboard", "Home");
        }
        catch (ServiceException exception)
        {
            ViewBag.Error = exception.Message;
            return View();
        }
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Register(string? role)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Dashboard", "Home");
        }

        ViewData["Role"] = role == "Supplier" ? "Supplier" : "Farmer";
        return View();
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Register(string name, string email, string password, string role, string region)
    {
        try
        {
            await api.Post<Account>(
                "Admin", "register", new Actor("anonymous", "Guest"),
                new Registration(name, email, password, role, region));

            TempData["Message"] = "Account created. Please sign in.";
            return RedirectToAction(nameof(Login));
        }
        catch (ServiceException exception)
        {
            ViewData["Role"] = role == "Supplier" ? "Supplier" : "Farmer";
            ViewBag.Error = exception.Message;
            return View();
        }
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    public IActionResult Denied()
    {
        return View();
    }
}
