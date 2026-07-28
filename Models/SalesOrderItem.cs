namespace WMS.Models;

public class SalesOrderItem
{
    public int OrderItemId { get; set; }

    public int OrderId { get; set; }
    public SalesOrder? SalesOrder { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    public int QuantityOrdered { get; set; }
    public int QuantityPicked { get; set; }
    public int QuantityShipped { get; set; }
}
