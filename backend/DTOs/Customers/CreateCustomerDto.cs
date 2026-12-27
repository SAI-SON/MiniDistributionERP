using System.ComponentModel.DataAnnotations;

namespace DistributionERP.DTOs.Customers;

public class CreateCustomerDto
{
    [Required]
    [StringLength(30)]
    public string CustomerCode { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string ShopName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string ContactPerson { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    [Phone]
    public string Mobile { get; set; } = string.Empty;

    [Required]
    [StringLength(300)]
    public string Address { get; set; } = string.Empty;
}