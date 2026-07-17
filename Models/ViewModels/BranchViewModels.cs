using System.ComponentModel.DataAnnotations;

namespace WMS.Models.ViewModels;

public class BranchFormViewModel
{
    public int WarehouseId { get; set; }

    [Required]
    public string WarehouseName { get; set; } = string.Empty;

    public string? Address { get; set; }
    public string? Phone { get; set; }
    public bool IsActive { get; set; } = true;
}
