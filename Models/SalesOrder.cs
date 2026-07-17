namespace WMS.Models;

public class SalesOrder
{
    public int OrderId { get; set; }

    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }

    // Pending / Picking / Picked / Packed / Shipped / Delivered / Cancelled
    public string Status { get; set; } = "Pending";

    public DateTime OrderDate { get; set; } = DateTime.Now;
    public int CreatedBy { get; set; }

    public ICollection<SalesOrderItem> Items { get; set; } = new List<SalesOrderItem>();
}
