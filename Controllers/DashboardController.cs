using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WMS.Data;
using WMS.Models.ViewModels;

namespace WMS.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly AppDbContext _db;

    public DashboardController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var productsWithQty = await _db.Products
            .Where(p => p.IsActive)
            .Select(p => new
            {
                p.ProductId,
                p.ReorderLevel,
                Qty = _db.Inventory.Where(i => i.ProductId == p.ProductId).Sum(i => (int?)i.QuantityOnHand) ?? 0
            })
            .ToListAsync();

        // Low: at or below reorder level. High: more than double the reorder
        // level. Normal: everything in between.
        string Bucket(int qty, int reorder)
        {
            if (qty <= reorder) return "Low Stock";
            if (qty > reorder * 2) return "High Stock";
            return "Normal";
        }

        var stockLevelBreakdown = productsWithQty
            .Select(p => Bucket(p.Qty, p.ReorderLevel))
            .GroupBy(b => b)
            .Select(g => new StatusCountItem { Status = g.Key, Count = g.Count() })
            .ToList();

        var categoryStock = await _db.Categories
            .Select(c => new CategoryStockItem
            {
                CategoryName = c.CategoryName,
                TotalQuantity = _db.Inventory
                    .Where(i => i.Product!.CategoryId == c.CategoryId)
                    .Sum(i => (int?)i.QuantityOnHand) ?? 0
            })
            .Where(c => c.TotalQuantity > 0)
            .ToListAsync();

        var requestStatusBreakdown = await _db.ProductRequests
            .GroupBy(r => r.Status)
            .Select(g => new StatusCountItem { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        var recentRequests = await _db.ProductRequests
            .Include(r => r.Product)
            .Include(r => r.RequestedByUser)
            .OrderByDescending(r => r.RequestDate)
            .Take(5)
            .Select(r => new RecentRequestItem
            {
                ProductName = r.Product != null ? r.Product.ProductName : (r.RequestedProductName ?? "Unknown"),
                RequestedByName = r.RequestedByUser != null ? r.RequestedByUser.FullName : "-",
                Status = r.Status
            })
            .ToListAsync();

        var recentPOs = await _db.PurchaseOrders
            .Include(po => po.Supplier)
            .OrderByDescending(po => po.OrderDate)
            .Take(5)
            .ToListAsync();

        var recentDeliveries = new List<RecentDeliveryItem>();
        foreach (var po in recentPOs)
        {
            // Branch is only known once receiving has actually started (it's
            // picked on the Receiving screen) — look it up from the first
            // transaction logged against this PO, if any.
            var branchName = await _db.InventoryTransactions
                .Where(t => t.ReferenceType == "PO" && t.ReferenceId == po.POId)
                .Include(t => t.Location).ThenInclude(l => l!.Warehouse)
                .Select(t => t.Location!.Warehouse!.WarehouseName)
                .FirstOrDefaultAsync();

            recentDeliveries.Add(new RecentDeliveryItem
            {
                SupplierName = po.Supplier?.SupplierName ?? "-",
                BranchName = branchName ?? "Pending assignment",
                Status = po.Status
            });
        }

        var lowStockCount = stockLevelBreakdown.FirstOrDefault(s => s.Status == "Low Stock")?.Count ?? 0;

        var vm = new DashboardViewModel
        {
            TotalSkus = await _db.Products.CountAsync(p => p.IsActive),
            LowStockCount = lowStockCount,
            PendingOrders = await _db.SalesOrders.CountAsync(o => o.Status == "Pending" || o.Status == "Picking"),
            ShippedToday = await _db.Shipments.CountAsync(s => s.ShippedDate != null && s.ShippedDate.Value.Date == DateTime.Today),
            CategoryStock = categoryStock,
            StockLevelBreakdown = stockLevelBreakdown,
            RequestStatusBreakdown = requestStatusBreakdown,
            RecentRequests = recentRequests,
            RecentDeliveries = recentDeliveries
        };
        return View(vm);
    }
}
