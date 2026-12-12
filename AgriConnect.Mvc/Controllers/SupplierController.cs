using AgriConnect.Shared;
using AgriConnect.Mvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
namespace AgriConnect.Mvc.Controllers;
[Authorize(Roles = "Supplier")]
public class SupplierController(ServiceClient api) : RoleControllerBase(api)
{
    [HttpPost]
    public Task<IActionResult> SaveInventory(Inventory input) => Save<Inventory>("Supplier", "inventory", input, "Inventory saved.");
    [HttpPost]
    public Task<IActionResult> SubmitQuote(Quote input) => Save<Quote>("Supplier", "quotes", input, "Quotation submitted.");
    [HttpPost]
    public Task<IActionResult> UpdateDelivery(int id, string status) => Save<SupplyRequest>("Farmer", $"requests/{id}/delivery", new Delivery(status), "Delivery status updated.");
}
