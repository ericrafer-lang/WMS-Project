using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WMS.Data;

namespace WMS.Controllers;

[Authorize]
public class PickingController : Controller
{
    private readonly AppDbContext _db;

    public PickingController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var tasks = await _db.PickingTasks
            .Include(t => t.Order).ThenInclude(o => o!.Customer)
            .Include(t => t.AssignedToUser)
            .Where(t => t.Status != "Completed")
            .ToListAsync();
        return View(tasks);
    }

    public async Task<IActionResult> Details(int id)
    {
        var task = await _db.PickingTasks
            .Include(t => t.Order).ThenInclude(o => o!.Customer)
            .Include(t => t.Order).ThenInclude(o => o!.Items).ThenInclude(i => i.Product)
            .Include(t => t.AssignedToUser)
            .FirstOrDefaultAsync(t => t.PickTaskId == id);
        if (task == null) return NotFound();
        return View(task);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkPicked(int pickTaskId, int orderItemId, int quantityPicked)
    {
        var orderItem = await _db.SalesOrderItems.FindAsync(orderItemId);
        if (orderItem == null) return NotFound();

        orderItem.QuantityPicked = Math.Clamp(quantityPicked, 0, orderItem.QuantityOrdered);

        var task = await _db.PickingTasks.FindAsync(pickTaskId);
        if (task != null && task.Status == "Assigned")
        {
            task.Status = "InProgress";
            task.StartTime ??= DateTime.Now;
        }

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = pickTaskId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CompletePacking(int pickTaskId)
    {
        var task = await _db.PickingTasks
            .Include(t => t.Order).ThenInclude(o => o!.Items)
            .FirstOrDefaultAsync(t => t.PickTaskId == pickTaskId);
        if (task == null) return NotFound();

        bool allPicked = task.Order!.Items.All(i => i.QuantityPicked >= i.QuantityOrdered);
        if (!allPicked)
        {
            TempData["Error"] = "Not all items have been picked yet.";
            return RedirectToAction(nameof(Details), new { id = pickTaskId });
        }

        task.Status = "Completed";
        task.EndTime = DateTime.Now;
        task.Order.Status = "Packed";
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Order #{task.OrderId} marked as Packed — ready for Shipping.";
        return RedirectToAction(nameof(Index));
    }
}
