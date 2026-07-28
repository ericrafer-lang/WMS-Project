using System.ComponentModel.DataAnnotations;

namespace WMS.Models.ViewModels;

public class SOCreateLineViewModel
{
    public int ProductId { get; set; }
    public int QuantityOrdered { get; set; }
}

public class SalesOrderCreateViewModel
{
    [Required]
    public int CustomerId { get; set; }

    public List<SOCreateLineViewModel> Items { get; set; } = new();
}
