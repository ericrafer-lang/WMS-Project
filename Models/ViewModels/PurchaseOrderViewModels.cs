using System.ComponentModel.DataAnnotations;

namespace WMS.Models.ViewModels;

public class POCreateLineViewModel
{
    public int ProductId { get; set; }
    public int QuantityOrdered { get; set; }
}

public class PurchaseOrderCreateViewModel
{
    [Required]
    public int SupplierId { get; set; }

    public DateTime? ExpectedDate { get; set; }

    public List<POCreateLineViewModel> Items { get; set; } = new();
}

public class ReceiveLineViewModel
{
    public int POItemId { get; set; }
    public int QuantityToReceiveNow { get; set; }
}

public class PurchaseOrderReceiveViewModel
{
    public int POId { get; set; }
    public int LocationId { get; set; }
    public List<ReceiveLineViewModel> Lines { get; set; } = new();
}
