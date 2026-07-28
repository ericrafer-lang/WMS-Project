namespace WMS.Models;

// One row per (Product, Location) combination: how much of that product
// is currently sitting in that specific bin.
public class Inventory
{
    public int InventoryId { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    public int LocationId { get; set; }
    public Location? Location { get; set; }

    public int QuantityOnHand { get; set; }
    public int QuantityReserved { get; set; }
    public DateTime LastUpdated { get; set; } = DateTime.Now;
}
