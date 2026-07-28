namespace WMS.Models.ViewModels;

public class StockLevelRow
{
    public string SKU { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int QuantityOnHand { get; set; }
    public int ReorderLevel { get; set; }
}

public class InventoryReportViewModel
{
    public List<StockLevelRow> Rows { get; set; } = new();
    public List<StockLevelRow> ChartRows { get; set; } = new();
    public DateTime GeneratedAt { get; set; }
}
