using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WMS.Data;
using WMS.Models;
using WMS.Services;

namespace WMS.Controllers;

[Authorize]
public class ShippingController : Controller
{
    private readonly AppDbContext _db;
    private readonly IInventoryService _invService;

    public ShippingController(AppDbContext db, IInventoryService invService)
    {
        _db = db;
        _invService = invService;
    }

    public async Task<IActionResult> Index()
    {
        var orders = await _db.SalesOrders.Include(o => o.Customer)
            .Where(o => o.Status == "Packed").ToListAsync();
        return View(orders);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ship(int orderId, string carrierName, string trackingNumber)
    {
        var order = await _db.SalesOrders.Include(o => o.Items).FirstOrDefaultAsync(o => o.OrderId == orderId);
        if (order == null) return NotFound();

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

        foreach (var item in order.Items)
        {
            // Simplified for v1: ships from whichever location currently
            // holds this product. See PRD - Out of Scope for multi-location
            // pick/ship routing.
            var inv = await _db.Inventory.FirstOrDefaultAsync(i => i.ProductId == item.ProductId);
            if (inv == null) continue;

            item.QuantityShipped = item.QuantityPicked;
            await _invService.RecordTransactionAsync(
                item.ProductId, inv.LocationId, "OUT", -item.QuantityShipped, "SalesOrder", order.OrderId, userId);
        }

        order.Status = "Shipped";
        _db.Shipments.Add(new Shipment
        {
            OrderId = order.OrderId,
            CarrierName = carrierName,
            TrackingNumber = trackingNumber,
            ShippedDate = DateTime.Now,
            Status = "Shipped"
        });
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Order #{order.OrderId} marked as Shipped.";
        return RedirectToAction(nameof(Index));
    }
}
