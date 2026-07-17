namespace WMS.Models;

// Represents a bin/slot inside a warehouse (Aisle-Rack-Bin).
public class Location
{
    public int LocationId { get; set; }

    public int WarehouseId { get; set; }
    public Warehouse? Warehouse { get; set; }

    public string Aisle { get; set; } = string.Empty;
    public string Rack { get; set; } = string.Empty;
    public string Bin { get; set; } = string.Empty;
    public int Capacity { get; set; }
}
