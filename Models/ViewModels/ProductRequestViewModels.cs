using System.ComponentModel.DataAnnotations;

namespace WMS.Models.ViewModels;

public class ProductRequestCreateViewModel
{
    // 0 / null means "this is a brand new product" — use RequestedProductName instead.
    public int? ProductId { get; set; }

    public string? RequestedProductName { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
    public int QuantityRequested { get; set; }

    public string? Reason { get; set; }
}
