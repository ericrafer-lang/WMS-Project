namespace WMS.Models;

public class Product
{
    public int ProductId { get; set; }
    public string SKU { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;

    public int? CategoryId { get; set; }
    public Category? Category { get; set; }

    public string UnitOfMeasure { get; set; } = "pcs";
    public int ReorderLevel { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsActive { get; set; } = true;

    // Which suppliers can provide this product — many-to-many.
    public ICollection<Supplier> Suppliers { get; set; } = new List<Supplier>();
}
