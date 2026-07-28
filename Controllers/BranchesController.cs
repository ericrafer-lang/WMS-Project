using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WMS.Data;
using WMS.Models;
using WMS.Models.ViewModels;

namespace WMS.Controllers;

// "Branches" in the UI = Warehouse in the data model (same entity, friendlier name).
[Authorize(Policy = "AdminOnly")]
public class BranchesController : Controller
{
    private readonly AppDbContext _db;

    public BranchesController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var query = _db.Warehouses.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(w => w.WarehouseName.Contains(search));

        var branches = await query.OrderBy(w => w.WarehouseName).ToListAsync();
        return View(branches);
    }

    public IActionResult Create() => View(new BranchFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BranchFormViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var branch = new Warehouse
        {
            WarehouseName = model.WarehouseName,
            Address = model.Address,
            Phone = model.Phone,
            IsActive = true
        };
        _db.Warehouses.Add(branch);
        await _db.SaveChangesAsync();

        // Give every new branch one default bin so it's immediately usable
        // from Inventory/Receiving without an extra setup step.
        _db.Locations.Add(new Location
        {
            WarehouseId = branch.WarehouseId,
            Aisle = "A",
            Rack = "01",
            Bin = "01",
            Capacity = 1000
        });
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Branch \"{branch.WarehouseName}\" created with a default bin (A-01-01).";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var branch = await _db.Warehouses.FindAsync(id);
        if (branch == null) return NotFound();

        var model = new BranchFormViewModel
        {
            WarehouseId = branch.WarehouseId,
            WarehouseName = branch.WarehouseName,
            Address = branch.Address,
            Phone = branch.Phone,
            IsActive = branch.IsActive
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, BranchFormViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var branch = await _db.Warehouses.FindAsync(id);
        if (branch == null) return NotFound();

        branch.WarehouseName = model.WarehouseName;
        branch.Address = model.Address;
        branch.Phone = model.Phone;
        branch.IsActive = model.IsActive;
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Branch \"{branch.WarehouseName}\" updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var branch = await _db.Warehouses.FindAsync(id);
        if (branch == null) return NotFound();
        branch.IsActive = !branch.IsActive;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
