using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WMS.Data;
using WMS.Models;
using WMS.Models.ViewModels;
using WMS.Services;

namespace WMS.Controllers;

[Authorize]
public class ProductRequestsController : Controller
{
    private readonly AppDbContext _db;
    private readonly IInventoryService _invService;

    public ProductRequestsController(AppDbContext db, IInventoryService invService)
    {
        _db = db;
        _invService = invService;
    }

    public async Task<IActionResult> Index()
    {
        // Everyone sees the full list now — Warehouse Staff use this page to
        // monitor request status; only Admin/Supervisor can create or review.
        var requests = await _db.ProductRequests
            .Include(r => r.Product)
            .Include(r => r.RequestedByUser)
            .Include(r => r.ReviewedByUser)
            .OrderByDescending(r => r.RequestDate)
            .ToListAsync();

        return View(requests);
    }

    [Authorize(Policy = "AdminOrSupervisor")]
    public async Task<IActionResult> Create()
    {
        ViewBag.Products = await _db.Products.Where(p => p.IsActive).ToListAsync();
        return View(new ProductRequestCreateViewModel());
    }

    [HttpPost]
    [Authorize(Policy = "AdminOrSupervisor")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductRequestCreateViewModel model)
    {
        if (!model.ProductId.HasValue && string.IsNullOrWhiteSpace(model.RequestedProductName))
        {
            ModelState.AddModelError("", "Select an existing product, or enter a name for a new product.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Products = await _db.Products.Where(p => p.IsActive).ToListAsync();
            return View(model);
        }

        var request = new ProductRequest
        {
            RequestedBy = GetCurrentUserId(),
            ProductId = model.ProductId,
            RequestedProductName = model.ProductId.HasValue ? null : model.RequestedProductName,
            QuantityRequested = model.QuantityRequested,
            Reason = model.Reason,
            Status = "Pending",
            RequestDate = DateTime.Now
        };
        _db.ProductRequests.Add(request);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Product request submitted.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Policy = "AdminOrSupervisor")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id, string? reviewNotes)
    {
        var request = await _db.ProductRequests.FindAsync(id);
        if (request == null) return NotFound();
        if (request.Status != "Pending")
        {
            TempData["Error"] = "This request was already reviewed.";
            return RedirectToAction(nameof(Index));
        }

        var reviewerId = GetCurrentUserId();
        request.Status = "Approved";
        request.ReviewedBy = reviewerId;
        request.ReviewDate = DateTime.Now;
        request.ReviewNotes = reviewNotes;

        if (request.ProductId.HasValue)
        {
            // Restock of an existing product: add straight to whichever bin
            // already holds it, or the first available bin if it has none yet.
            var existingInv = await _db.Inventory.FirstOrDefaultAsync(i => i.ProductId == request.ProductId.Value);
            var locationId = existingInv?.LocationId ?? await _db.Locations.Select(l => l.LocationId).FirstOrDefaultAsync();

            if (locationId != 0)
            {
                await _invService.RecordTransactionAsync(
                    request.ProductId.Value, locationId, "IN", request.QuantityRequested,
                    "ProductRequest", request.RequestId, reviewerId);
            }
        }
        // Brand-new products (no ProductId) still need to be added manually
        // via Inventory > Add Stock Item — approving here just tells the
        // requester it's been greenlit.

        await _db.SaveChangesAsync();
        TempData["Success"] = $"Request #{request.RequestId} approved.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Policy = "AdminOrSupervisor")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string? reviewNotes)
    {
        var request = await _db.ProductRequests.FindAsync(id);
        if (request == null) return NotFound();
        if (request.Status != "Pending")
        {
            TempData["Error"] = "This request was already reviewed.";
            return RedirectToAction(nameof(Index));
        }

        request.Status = "Rejected";
        request.ReviewedBy = GetCurrentUserId();
        request.ReviewDate = DateTime.Now;
        request.ReviewNotes = reviewNotes;
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Request #{request.RequestId} rejected.";
        return RedirectToAction(nameof(Index));
    }

    private int GetCurrentUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
}
