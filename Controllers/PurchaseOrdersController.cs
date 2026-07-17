using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WMS.Data;
using WMS.Models;
using WMS.Models.ViewModels;
using WMS.Services;

namespace WMS.Controllers;

// "Receiving" module in the PRD.
[Authorize]
public class PurchaseOrdersController : Controller
{
    private readonly AppDbContext _db;
    private readonly IInventoryService _invService;

    public PurchaseOrdersController(AppDbContext db, IInventoryService invService)
    {
        _db = db;
        _invService = invService;
    }

    public async Task<IActionResult> Index()
    {
        var pos = await _db.PurchaseOrders.Include(po => po.Supplier)
            .OrderByDescending(po => po.OrderDate).ToListAsync();
        return View(pos);
    }

    [Authorize(Policy = "AdminOrSupervisor")]
    public async Task<IActionResult> Create()
    {
        ViewBag.Suppliers = await _db.Suppliers.ToListAsync();
        ViewBag.Products = await _db.Products.Where(p => p.IsActive).ToListAsync();
        return View(new PurchaseOrderCreateViewModel());
    }

    [HttpPost]
    [Authorize(Policy = "AdminOrSupervisor")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PurchaseOrderCreateViewModel model)
    {
        var validLines = model.Items?.Where(i => i.ProductId > 0 && i.QuantityOrdered > 0).ToList()
                          ?? new List<POCreateLineViewModel>();

        if (!ModelState.IsValid || !validLines.Any())
        {
            if (!validLines.Any()) ModelState.AddModelError("", "Add at least one line item.");
            ViewBag.Suppliers = await _db.Suppliers.ToListAsync();
            ViewBag.Products = await _db.Products.Where(p => p.IsActive).ToListAsync();
            return View(model);
        }

        var po = new PurchaseOrder
        {
            SupplierId = model.SupplierId,
            Status = "Approved",
            OrderDate = DateTime.Now,
            ExpectedDate = model.ExpectedDate,
            CreatedBy = GetCurrentUserId()
        };
        foreach (var item in validLines)
        {
            po.Items.Add(new PurchaseOrderItem { ProductId = item.ProductId, QuantityOrdered = item.QuantityOrdered });
        }

        _db.PurchaseOrders.Add(po);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Purchase Order #{po.POId} created.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var po = await _db.PurchaseOrders
            .Include(p => p.Supplier)
            .Include(p => p.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(p => p.POId == id);
        if (po == null) return NotFound();

        ViewBag.Locations = await _db.Locations.Include(l => l.Warehouse).ToListAsync();
        return View(po);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Receive(PurchaseOrderReceiveViewModel model)
    {
        var po = await _db.PurchaseOrders.Include(p => p.Items)
            .FirstOrDefaultAsync(p => p.POId == model.POId);
        if (po == null) return NotFound();

        var userId = GetCurrentUserId();
        foreach (var line in model.Lines.Where(l => l.QuantityToReceiveNow > 0))
        {
            var item = po.Items.FirstOrDefault(i => i.POItemId == line.POItemId);
            if (item == null) continue;

            var remaining = item.QuantityOrdered - item.QuantityReceived;
            var qty = Math.Min(line.QuantityToReceiveNow, remaining);
            if (qty <= 0) continue;

            item.QuantityReceived += qty;
            await _invService.RecordTransactionAsync(item.ProductId, model.LocationId, "IN", qty, "PO", po.POId, userId);
        }

        po.Status = po.Items.All(i => i.QuantityReceived >= i.QuantityOrdered) ? "Received" : "PartiallyReceived";
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Receiving confirmed for PO #{po.POId}.";
        return RedirectToAction(nameof(Details), new { id = po.POId });
    }

    private int GetCurrentUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
}
