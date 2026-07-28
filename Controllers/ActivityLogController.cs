using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WMS.Data;

namespace WMS.Controllers;

// Read-only feed built from InventoryTransactions — every stock movement
// already gets logged there by InventoryService, so this page just displays it.
[Authorize(Policy = "AdminOrSupervisor")]
public class ActivityLogController : Controller
{
    private readonly AppDbContext _db;

    public ActivityLogController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var logs = await _db.InventoryTransactions
            .Include(t => t.Product)
            .Include(t => t.Location).ThenInclude(l => l!.Warehouse)
            .Include(t => t.PerformedByUser)
            .OrderByDescending(t => t.TransactionDate)
            .Take(200)
            .ToListAsync();
        return View(logs);
    }
}
