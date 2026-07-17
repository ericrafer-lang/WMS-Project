using System.ComponentModel.DataAnnotations;

namespace WMS.Models.ViewModels;

public class InventoryListItemViewModel
{
    public int ProductId { get; set; }
    public string SKU { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string LocationSummary { get; set; } = string.Empty;
    public int QuantityOnHand { get; set; }
    public int ReorderLevel { get; set; }
    public bool IsLowStock { get; set; }
}

public class StockItemViewModel
{
    public int ProductId { get; set; }

    [Required]
    public string SKU { get; set; } = string.Empty;

    [Required]
    public string ProductName { get; set; } = string.Empty;

    public int? CategoryId { get; set; }

    public string UnitOfMeasure { get; set; } = "pcs";

    [Required]
    public int LocationId { get; set; }

    public int QuantityOnHand { get; set; }
    public int ReorderLevel { get; set; }
    public decimal UnitPrice { get; set; }
}
