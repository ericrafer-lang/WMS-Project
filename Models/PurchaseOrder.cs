namespace WMS.Models;

public class PurchaseOrder
{
    public int POId { get; set; }

    public int SupplierId { get; set; }
    public Supplier? Supplier { get; set; }

    // Draft / Approved / PartiallyReceived / Received / Closed
    public string Status { get; set; } = "Draft";

    public DateTime OrderDate { get; set; } = DateTime.Now;
    public DateTime? ExpectedDate { get; set; }

    public int CreatedBy { get; set; }

    public ICollection<PurchaseOrderItem> Items { get; set; } = new List<PurchaseOrderItem>();
}
