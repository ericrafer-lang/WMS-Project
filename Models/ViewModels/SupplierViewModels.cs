using System.ComponentModel.DataAnnotations;

namespace WMS.Models.ViewModels;

public class SupplierFormViewModel
{
    public int SupplierId { get; set; }

    [Required]
    public string SupplierName { get; set; } = string.Empty;

    public string? ContactPerson { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;

    // Checkbox list of Product IDs this supplier provides.
    public List<int> SelectedProductIds { get; set; } = new();
}
