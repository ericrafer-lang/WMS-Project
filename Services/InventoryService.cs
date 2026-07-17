using Microsoft.EntityFrameworkCore;
using WMS.Data;
using WMS.Models;

namespace WMS.Services;

public class InventoryService : IInventoryService
{
    private readonly AppDbContext _db;

    public InventoryService(AppDbContext db)
    {
        _db = db;
    }

    public async Task RecordTransactionAsync(
        int productId,
        int locationId,
        string transactionType,
        int quantity,
        string? referenceType,
        int? referenceId,
        int performedBy)
    {
        // 1. Log the movement — this is what makes stock counts auditable.
        _db.InventoryTransactions.Add(new InventoryTransaction
        {
            ProductId = productId,
            LocationId = locationId,
            TransactionType = transactionType,
            Quantity = quantity,
            ReferenceType = referenceType,
            ReferenceId = referenceId,
            PerformedBy = performedBy,
            TransactionDate = DateTime.Now
        });

        // 2. Update (or create) the running Inventory total for this bin.
        var inv = await _db.Inventory
            .FirstOrDefaultAsync(i => i.ProductId == productId && i.LocationId == locationId);

        if (inv == null)
        {
            inv = new Inventory { ProductId = productId, LocationId = locationId, QuantityOnHand = 0 };
            _db.Inventory.Add(inv);
        }

        inv.QuantityOnHand += quantity;
        if (inv.QuantityOnHand < 0) inv.QuantityOnHand = 0; // safety guard against bad input
        inv.LastUpdated = DateTime.Now;

        await _db.SaveChangesAsync();
    }
}
