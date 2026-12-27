using System.ComponentModel.DataAnnotations;

namespace DistributionERP.DTOs.Suppliers;

public class CreateSupplierDto
{
    [Required]
    [StringLength(30)]
    public string SupplierCode { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    [Phone]
    public string Mobile { get; set; } = string.Empty;

    [Required]
    [StringLength(300)]
    public string Address { get; set; } = string.Empty;
}