using System.ComponentModel.DataAnnotations;

namespace UserManagementApi.Models;

public class UpdateUserRequest
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(120, MinimumLength = 1, ErrorMessage = "Name must be between 1 and 120 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Email must be a valid address.")]
    [StringLength(256, ErrorMessage = "Email is too long.")]
    public string Email { get; set; } = string.Empty;
}
