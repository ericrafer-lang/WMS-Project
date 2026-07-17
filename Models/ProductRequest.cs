namespace WMS.Models;

// A Warehouse Staff request for more stock of an existing product, or for a
// brand-new product to be added to the catalog. Admin/Supervisor reviews and
// Approves (which logs an inventory IN transaction if it's an existing
// product) or Rejects.
public class ProductRequest
{
    public int RequestId { get; set; }

    public int RequestedBy { get; set; }
    public User? RequestedByUser { get; set; }

    // Set when requesting more stock of a product that's already in the catalog.
    public int? ProductId { get; set; }
    public Product? Product { get; set; }

    // Used instead of ProductId when requesting a brand new product that
    // doesn't exist in the catalog yet.
    public string? RequestedProductName { get; set; }

    public int QuantityRequested { get; set; }
    public string? Reason { get; set; }

    // Pending / Approved / Rejected
    public string Status { get; set; } = "Pending";

    public DateTime RequestDate { get; set; } = DateTime.Now;

    public int? ReviewedBy { get; set; }
    public User? ReviewedByUser { get; set; }
    public DateTime? ReviewDate { get; set; }
    public string? ReviewNotes { get; set; }
}
