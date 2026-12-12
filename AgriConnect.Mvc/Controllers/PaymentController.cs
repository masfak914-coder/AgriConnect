using AgriConnect.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnect.Mvc.Controllers;

[Authorize(Roles = "Farmer,Supplier,Admin")]
public class PaymentController(ServiceClient api) : RoleControllerBase(api)
{
    [HttpGet, Authorize(Roles = "Farmer")]
    public async Task<IActionResult> Checkout(int id)
    {
        try
        {
            var order = await api.Get<SupplyRequest>("Farmer", $"requests/{id}", Current);
            var payments = await api.Get<List<Payment>>("Farmer", "payments", Current);
            var existing = payments.SingleOrDefault(p => p.RequestId == id);
            if (existing != null) return RedirectToAction(nameof(Receipt), new { id = existing.Id });
            if (order.Status != "Confirmed" || order.Total is null || order.DeliveryStatus != "Not dispatched")
            {
                TempData["Error"] = "Payment is available for confirmed orders before dispatch.";
                return RedirectToAction("Dashboard", "Home");
            }
            return View(order);
        }
        catch (ServiceException e)
        {
            TempData["Error"] = e.Message;
            return RedirectToAction("Dashboard", "Home");
        }
    }

    [HttpPost, Authorize(Roles = "Farmer")]
    public async Task<IActionResult> Pay(int id, string paymentMethod)
    {
        if (!ModelState.IsValid) return RedirectToAction(nameof(Checkout), new { id });
        try
        {
            var payment = await api.Post<Payment>("Farmer", "payments", Current, new PaymentSelection(id, paymentMethod));
            TempData["PaymentNotice"] = payment.PaymentMethod == "OnlineDemo" ? "Demo payment successful. No money was charged." : "Cash on Delivery selected. Payment is pending.";
            return RedirectToAction(nameof(Receipt), new { id = payment.Id });
        }
        catch (ServiceException e)
        {
            TempData["Error"] = e.Message;
            return RedirectToAction(nameof(Checkout), new { id });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Receipt(int id)
    {
        try { return View(await api.Get<Payment>("Farmer", $"payments/{id}", Current)); }
        catch (ServiceException e) { TempData["Error"] = e.Message; return RedirectToAction("Dashboard", "Home"); }
    }

    [HttpPost, Authorize(Roles = "Supplier")]
    public Task<IActionResult> ConfirmCash(int id) => Save<Payment>("Farmer", $"payments/{id}/confirm", new { confirmed = true }, "Demo cash collection confirmed.");
}
