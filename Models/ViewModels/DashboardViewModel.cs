namespace WMS.Models.ViewModels;

public class DashboardViewModel
{
    public int TotalSkus { get; set; }
    public int LowStockCount { get; set; }
    public int PendingOrders { get; set; }
    public int ShippedToday { get; set; }

    public List<CategoryStockItem> CategoryStock { get; set; } = new();
    public List<StatusCountItem> StockLevelBreakdown { get; set; } = new();
    public List<StatusCountItem> RequestStatusBreakdown { get; set; } = new();

    public List<RecentRequestItem> RecentRequests { get; set; } = new();
    public List<RecentDeliveryItem> RecentDeliveries { get; set; } = new();
}

public class CategoryStockItem
{
    public string CategoryName { get; set; } = string.Empty;
    public int TotalQuantity { get; set; }
}

public class StatusCountItem
{
    public string Status { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class RecentRequestItem
{
    public string ProductName { get; set; } = string.Empty;
    public string RequestedByName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}

public class RecentDeliveryItem
{
    public string SupplierName { get; set; } = string.Empty;
    public string BranchName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}
