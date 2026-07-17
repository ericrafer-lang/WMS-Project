namespace WMS.Models;

public class Shipment
{
    public int ShipmentId { get; set; }

    public int OrderId { get; set; }
    public SalesOrder? Order { get; set; }

    public string? CarrierName { get; set; }
    public string? TrackingNumber { get; set; }
    public DateTime? ShippedDate { get; set; }

    // Preparing / Shipped / Delivered
    public string Status { get; set; } = "Preparing";
}
