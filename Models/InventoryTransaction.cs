namespace WMS.Models;

// Audit trail: every single stock movement (receiving, shipping, manual
// adjustment) gets one row here. This is what makes stock counts traceable.
public class InventoryTransaction
{
    public int TransactionId { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    public int LocationId { get; set; }
    public Location? Location { get; set; }

    // IN / OUT / ADJUST / TRANSFER
    public string TransactionType { get; set; } = string.Empty;

    // Signed quantity: positive for IN, negative for OUT.
    public int Quantity { get; set; }

    // What triggered this movement, e.g. "PO" + POId, or "SalesOrder" + OrderId.
    public string? ReferenceType { get; set; }
    public int? ReferenceId { get; set; }

    public int PerformedBy { get; set; }
    public User? PerformedByUser { get; set; }

    public DateTime TransactionDate { get; set; } = DateTime.Now;
}
