using AgriConnect.Shared;
using AgriConnect.Mvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
namespace AgriConnect.Mvc.Controllers;
[Authorize(Roles = "Admin")]
public class AdminController(ServiceClient api) : RoleControllerBase(api)
{
    [HttpGet]
    public async Task<IActionResult> ExportOrders()
    {
        try
        {
            var actor = new Actor(User.Identity!.Name!, "Admin");
            var orders = await api.Get<List<SupplyRequest>>("Farmer", "requests", actor);
            string Cell(string? value)
            {
                var s = value ?? "";
                if (s.TrimStart().StartsWith("=") || s.TrimStart().StartsWith("+") || s.TrimStart().StartsWith("-") || s.TrimStart().StartsWith("@")) s = "'" + s;
                return "\"" + s.Replace("\"", "\"\"") + "\"";
            }
            var csv = new System.Text.StringBuilder("Id,Item,District,Quantity,Total,Delivery\r\n");
            foreach (var r in orders.Where(r => r.Status == "Confirmed"))
                csv.AppendLine(string.Join(",", r.Id.ToString(), Cell(r.Item), Cell(r.Region), r.Quantity.ToString(), r.Total?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "", Cell(r.DeliveryStatus)));
            return File(System.Text.Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "orders.csv");
        }
        catch (ServiceException e) { TempData["Error"] = e.Message; return RedirectToAction("Dashboard", "Home"); }
    }

    [HttpPost]
    public Task<IActionResult> AssignOfficer(int id, string email) => Save<SupplyRequest>("Farmer", $"requests/{id}/assign", new OfficerAssignment(email), "Officer assigned.");
    [HttpPost]
    public Task<IActionResult> ChangeRegion(int id, string region) => Save<Account>("Admin", $"accounts/{id}/region", new RegionChange(region), "District updated.");
    [HttpPost]
    public Task<IActionResult> ChangeAccount(int id, bool active) => Save<Account>("Admin", $"accounts/{id}/status", new AccountStatus(active), "Account status updated.");
}
