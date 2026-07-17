using System.ComponentModel.DataAnnotations;

namespace WMS.Models.ViewModels;

public class UserCreateViewModel
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string FullName { get; set; } = string.Empty;

    public string? Email { get; set; }

    [Required]
    public int RoleId { get; set; }

    [Required]
    [MinLength(6)]
    public string Password { get; set; } = string.Empty;
}
