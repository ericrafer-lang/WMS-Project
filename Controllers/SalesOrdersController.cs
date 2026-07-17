using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WMS.Data;
using WMS.Models;
using WMS.Models.ViewModels;

namespace WMS.Controllers;

// Creating a Sales Order is what kicks off Picking -> Packing -> Shipping.
// (Not its own item in the PRD's module list — it's the entry point that
// feeds the Picking/Packing module.)
[Authorize]
public class SalesOrdersController : Controller
{
    private readonly AppDbContext _db;

    public SalesOrdersController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var orders = await _db.SalesOrders.Include(o => o.Customer)
            .OrderByDescending(o => o.OrderDate).ToListAsync();
        return View(orders);
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Customers = await _db.Customers.ToListAsync();
        ViewBag.Products = await _db.Products.Where(p => p.IsActive).ToListAsync();
        return View(new SalesOrderCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SalesOrderCreateViewModel model)
    {
        var validLines = model.Items?.Where(i => i.ProductId > 0 && i.QuantityOrdered > 0).ToList()
                          ?? new List<SOCreateLineViewModel>();

        if (!ModelState.IsValid || !validLines.Any())
        {
            if (!validLines.Any()) ModelState.AddModelError("", "Add at least one line item.");
            ViewBag.Customers = await _db.Customers.ToListAsync();
            ViewBag.Products = await _db.Products.Where(p => p.IsActive).ToListAsync();
            return View(model);
        }

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
        var order = new SalesOrder
        {
            CustomerId = model.CustomerId,
            Status = "Pending",
            OrderDate = DateTime.Now,
            CreatedBy = userId
        };
        foreach (var item in validLines)
        {
            order.Items.Add(new SalesOrderItem { ProductId = item.ProductId, QuantityOrdered = item.QuantityOrdered });
        }
        _db.SalesOrders.Add(order);
        await _db.SaveChangesAsync();

        // Auto-create the picking task so it immediately shows up in the
        // Picking/Packing module (see PRD - System Flow).
        _db.PickingTasks.Add(new PickingTask
        {
            OrderId = order.OrderId,
            AssignedTo = userId,
            Status = "Assigned"
        });
        order.Status = "Picking";
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Sales Order #{order.OrderId} created and sent to Picking.";
        return RedirectToAction(nameof(Index));
    }
}
