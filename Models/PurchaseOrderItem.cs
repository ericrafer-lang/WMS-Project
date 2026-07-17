namespace WMS.Models;

public class PurchaseOrderItem
{
    public int POItemId { get; set; }

    public int POId { get; set; }
    public PurchaseOrder? PurchaseOrder { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    public int QuantityOrdered { get; set; }
    public int QuantityReceived { get; set; }
}
