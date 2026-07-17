using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WMS.Data;
using WMS.Models;
using WMS.Models.ViewModels;
using WMS.Services;

namespace WMS.Controllers;

[Authorize(Policy = "AdminOnly")]
public class InventoryController : Controller
{
    private readonly AppDbContext _db;
    private readonly IInventoryService _invService;

    public InventoryController(AppDbContext db, IInventoryService invService)
    {
        _db = db;
        _invService = invService;
    }

    public async Task<IActionResult> Index(string? search, int? categoryId)
    {
        var query = _db.Products.Include(p => p.Category).Where(p => p.IsActive).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.SKU.Contains(search) || p.ProductName.Contains(search));
        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId);

        var products = await query.ToListAsync();
        var rows = new List<InventoryListItemViewModel>();

        foreach (var product in products)
        {
            var inv = await _db.Inventory.Include(i => i.Location).ThenInclude(l => l!.Warehouse)
                .Where(i => i.ProductId == product.ProductId).ToListAsync();
            var qty = inv.Sum(i => i.QuantityOnHand);

            rows.Add(new InventoryListItemViewModel
            {
                ProductId = product.ProductId,
                SKU = product.SKU,
                ProductName = product.ProductName,
                CategoryName = product.Category?.CategoryName ?? "-",
                LocationSummary = inv.Any()
                    ? string.Join(", ", inv.Select(i => $"{i.Location!.Aisle}-{i.Location.Rack}-{i.Location.Bin}"))
                    : "Unassigned",
                QuantityOnHand = qty,
                ReorderLevel = product.ReorderLevel,
                IsLowStock = qty <= product.ReorderLevel
            });
        }

        ViewBag.Categories = await _db.Categories.ToListAsync();
        return View(rows);
    }

    public async Task<IActionResult> Create()
    {
        await PopulateDropdownsAsync();
        return View(new StockItemViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StockItemViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync();
            return View(model);
        }

        var product = new Product
        {
            SKU = model.SKU,
            ProductName = model.ProductName,
            CategoryId = model.CategoryId,
            UnitOfMeasure = model.UnitOfMeasure,
            ReorderLevel = model.ReorderLevel,
            UnitPrice = model.UnitPrice,
            IsActive = true
        };
        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        if (model.QuantityOnHand > 0)
        {
            await _invService.RecordTransactionAsync(
                product.ProductId, model.LocationId, "IN", model.QuantityOnHand, "Adjustment", null, GetCurrentUserId());
        }

        TempData["Success"] = $"Stock item {product.SKU} created.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null) return NotFound();
        var inv = await _db.Inventory.FirstOrDefaultAsync(i => i.ProductId == id);

        var model = new StockItemViewModel
        {
            ProductId = product.ProductId,
            SKU = product.SKU,
            ProductName = product.ProductName,
            CategoryId = product.CategoryId,
            UnitOfMeasure = product.UnitOfMeasure,
            ReorderLevel = product.ReorderLevel,
            UnitPrice = product.UnitPrice,
            LocationId = inv?.LocationId ?? 0,
            QuantityOnHand = inv?.QuantityOnHand ?? 0
        };
        await PopulateDropdownsAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, StockItemViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync();
            return View(model);
        }

        var product = await _db.Products.FindAsync(id);
        if (product == null) return NotFound();

        product.ProductName = model.ProductName;
        product.CategoryId = model.CategoryId;
        product.UnitOfMeasure = model.UnitOfMeasure;
        product.ReorderLevel = model.ReorderLevel;
        product.UnitPrice = model.UnitPrice;
        await _db.SaveChangesAsync();

        // Any change in quantity is logged as an ADJUST transaction rather
        // than edited directly, so the movement stays in the audit trail.
        var inv = await _db.Inventory.FirstOrDefaultAsync(i => i.ProductId == id && i.LocationId == model.LocationId);
        var currentQty = inv?.QuantityOnHand ?? 0;
        var diff = model.QuantityOnHand - currentQty;
        if (diff != 0)
        {
            await _invService.RecordTransactionAsync(id, model.LocationId, "ADJUST", diff, "Adjustment", null, GetCurrentUserId());
        }

        TempData["Success"] = $"Stock item {product.SKU} updated.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateDropdownsAsync()
    {
        ViewBag.Categories = await _db.Categories.ToListAsync();
        ViewBag.Locations = await _db.Locations.Include(l => l.Warehouse).ToListAsync();
    }

    private int GetCurrentUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
}
