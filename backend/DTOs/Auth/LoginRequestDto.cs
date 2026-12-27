using System.ComponentModel.DataAnnotations;

namespace DistributionERP.DTOs.Auth;

public class LoginRequestDto
{
    [Required]
    [StringLength(100)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [StringLength(128)]
    public string Password { get; set; } = string.Empty;
}