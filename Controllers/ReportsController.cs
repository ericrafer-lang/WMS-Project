using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WMS.Data;
using WMS.Models.ViewModels;

namespace WMS.Controllers;

[Authorize(Policy = "AdminOrSupervisor")]
public class ReportsController : Controller
{
    private readonly AppDbContext _db;

    public ReportsController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> StockLevels()
    {
        var products = await _db.Products.Include(p => p.Category).Where(p => p.IsActive).ToListAsync();
        var rows = new List<StockLevelRow>();
        foreach (var p in products)
        {
            var qty = await _db.Inventory.Where(i => i.ProductId == p.ProductId)
                .SumAsync(i => (int?)i.QuantityOnHand) ?? 0;
            rows.Add(new StockLevelRow
            {
                SKU = p.SKU,
                ProductName = p.ProductName,
                Category = p.Category?.CategoryName ?? "-",
                QuantityOnHand = qty,
                ReorderLevel = p.ReorderLevel
            });
        }

        var vm = new InventoryReportViewModel
        {
            Rows = rows.OrderByDescending(r => r.QuantityOnHand).ToList(),
            ChartRows = rows.OrderByDescending(r => r.QuantityOnHand).Take(15).ToList(),
            GeneratedAt = DateTime.Now
        };
        return View(vm);
    }

    public async Task<IActionResult> ExportStockLevelsCsv()
    {
        var products = await _db.Products.Include(p => p.Category).Where(p => p.IsActive).ToListAsync();
        var sb = new StringBuilder();
        sb.AppendLine("SKU,ProductName,Category,QuantityOnHand,ReorderLevel");
        foreach (var p in products)
        {
            var qty = await _db.Inventory.Where(i => i.ProductId == p.ProductId)
                .SumAsync(i => (int?)i.QuantityOnHand) ?? 0;
            sb.AppendLine($"{p.SKU},{p.ProductName},{p.Category?.CategoryName},{qty},{p.ReorderLevel}");
        }
        var bytes = Encoding.UTF8.GetBytes(sb.ToString());
        return File(bytes, "text/csv", "stock_levels.csv");
    }
}
