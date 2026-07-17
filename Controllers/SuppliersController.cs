using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WMS.Data;
using WMS.Models;
using WMS.Models.ViewModels;

namespace WMS.Controllers;

[Authorize(Policy = "AdminOnly")]
public class SuppliersController : Controller
{
    private readonly AppDbContext _db;

    public SuppliersController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? search, bool? activeOnly)
    {
        var query = _db.Suppliers.Include(s => s.Products).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(s => s.SupplierName.Contains(search));
        if (activeOnly.HasValue)
            query = query.Where(s => s.IsActive == activeOnly.Value);

        var suppliers = await query.OrderBy(s => s.SupplierName).ToListAsync();
        return View(suppliers);
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Products = await _db.Products.Where(p => p.IsActive).ToListAsync();
        return View(new SupplierFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SupplierFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Products = await _db.Products.Where(p => p.IsActive).ToListAsync();
            return View(model);
        }

        var supplier = new Supplier
        {
            SupplierName = model.SupplierName,
            ContactPerson = model.ContactPerson,
            Email = model.Email,
            Phone = model.Phone,
            Address = model.Address,
            IsActive = true
        };

        if (model.SelectedProductIds.Any())
        {
            var products = await _db.Products.Where(p => model.SelectedProductIds.Contains(p.ProductId)).ToListAsync();
            foreach (var p in products) supplier.Products.Add(p);
        }

        _db.Suppliers.Add(supplier);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Supplier \"{supplier.SupplierName}\" created.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var supplier = await _db.Suppliers.Include(s => s.Products).FirstOrDefaultAsync(s => s.SupplierId == id);
        if (supplier == null) return NotFound();

        var model = new SupplierFormViewModel
        {
            SupplierId = supplier.SupplierId,
            SupplierName = supplier.SupplierName,
            ContactPerson = supplier.ContactPerson,
            Email = supplier.Email,
            Phone = supplier.Phone,
            Address = supplier.Address,
            IsActive = supplier.IsActive,
            SelectedProductIds = supplier.Products.Select(p => p.ProductId).ToList()
        };
        ViewBag.Products = await _db.Products.Where(p => p.IsActive).ToListAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SupplierFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Products = await _db.Products.Where(p => p.IsActive).ToListAsync();
            return View(model);
        }

        var supplier = await _db.Suppliers.Include(s => s.Products).FirstOrDefaultAsync(s => s.SupplierId == id);
        if (supplier == null) return NotFound();

        supplier.SupplierName = model.SupplierName;
        supplier.ContactPerson = model.ContactPerson;
        supplier.Email = model.Email;
        supplier.Phone = model.Phone;
        supplier.Address = model.Address;
        supplier.IsActive = model.IsActive;

        supplier.Products.Clear();
        if (model.SelectedProductIds.Any())
        {
            var products = await _db.Products.Where(p => model.SelectedProductIds.Contains(p.ProductId)).ToListAsync();
            foreach (var p in products) supplier.Products.Add(p);
        }

        await _db.SaveChangesAsync();
        TempData["Success"] = $"Supplier \"{supplier.SupplierName}\" updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var supplier = await _db.Suppliers.FindAsync(id);
        if (supplier == null) return NotFound();
        supplier.IsActive = !supplier.IsActive;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
