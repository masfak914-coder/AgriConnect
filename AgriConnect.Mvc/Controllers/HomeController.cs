using AgriConnect.Mvc.Models;
using AgriConnect.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AgriConnect.Mvc.Controllers;

public class HomeController(ServiceClient api) : Controller
{
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Marketplace(string? search)
    {
        ViewBag.Search = search;
        try
        {
            var crops = await api.Get<List<Crop>>("Farmer", "crops", new Actor("anonymous", "Guest"));
            return View(crops.Where(x => string.IsNullOrWhiteSpace(search) || x.Name.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase)).ToList());
        }
        catch (ServiceException)
        {
            ViewBag.Error = "Marketplace is temporarily unavailable.";
            return View(new List<Crop>());
        }
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
        var model = new AgriConnect.Mvc.Models.Dashboard();
        var actor = new Actor(User.Identity!.Name!, User.FindFirstValue(ClaimTypes.Role)!);

        async Task<List<T>> Load<T>(string service, string path)
        {
            try
            {
                return await api.Get<List<T>>(service, path, actor);
            }
            catch (ServiceException exception)
            {
                lock (model.Errors) model.Errors.Add(exception.Message);
                return [];
            }
        }

        var requestsTask = Load<SupplyRequest>("Farmer", "requests");
        var cropsTask = Load<Crop>("Farmer", "crops");
        var adviceTask = Load<Recommendation>("Officer", "recommendations");
        await Task.WhenAll(requestsTask, cropsTask, adviceTask);
        model.Requests = await requestsTask;
        model.Crops = await cropsTask;
        model.Recommendations = await adviceTask;

        if (actor.Role is "Farmer" or "Officer")
        {
            foreach (var request in model.Requests)
            {
                model.Quotes.AddRange(await Load<Quote>("Supplier", $"quotes/{request.Id}"));
            }
        }

        if (actor.Role is "Supplier" or "Admin")
        {
            model.Inventory = await Load<Inventory>("Supplier", "inventory");
            model.Quotes = await Load<Quote>("Supplier", "quotes");
        }

        if (actor.Role is "Officer" or "Admin")
        {
            model.Decisions = await Load<Decision>("Officer", "decisions");
        }

        if (actor.Role == "Admin")
        {
            model.Accounts = await Load<Account>("Admin", "accounts");
        }

        if (actor.Role is "Farmer" or "Supplier" or "Admin")
            model.Payments = await Load<Payment>("Farmer", "payments");

        return View(model);
    }
}
