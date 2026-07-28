namespace WMS.Models;

public class Supplier
{
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public string? ContactPerson { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;

    // Which products this supplier can provide — many-to-many.
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
