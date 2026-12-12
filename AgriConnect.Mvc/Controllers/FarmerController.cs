using AgriConnect.Shared;
using AgriConnect.Mvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
namespace AgriConnect.Mvc.Controllers;
[Authorize(Roles = "Farmer")]
public class FarmerController(ServiceClient api) : RoleControllerBase(api)
{
    [HttpPost]
    public Task<IActionResult> RequestSupply(SupplyRequest input) => Save<SupplyRequest>("Farmer", "requests", input, "Supply request submitted.");
    [HttpPost]
    public Task<IActionResult> PublishCrop(Crop input) => Save<Crop>("Farmer", "crops", input, "Crop listing published.");
    [HttpPost]
    public async Task<IActionResult> RemoveCrop(int id)
    {
        try { await api.Delete<Crop>("Farmer", $"crops/{id}", Current); TempData["Message"] = "Crop listing removed."; }
        catch (ServiceException e) { TempData["Error"] = e.Message; }
        return RedirectToAction("Dashboard", "Home");
    }
    [HttpPost]
    public async Task<IActionResult> Confirm(int id, int quoteId)
    {
        if (!ModelState.IsValid) return RedirectToAction("Dashboard", "Home");
        try
        {
            await api.Post<SupplyRequest>("Farmer", $"requests/{id}/confirm", Current, new Selection(quoteId));
            return RedirectToAction("Checkout", "Payment", new { id });
        }
        catch (ServiceException e)
        {
            TempData["Error"] = e.Message;
            return RedirectToAction("Dashboard", "Home");
        }
    }
}
