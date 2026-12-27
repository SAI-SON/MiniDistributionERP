using System.ComponentModel.DataAnnotations;

namespace DistributionERP.DTOs.Products;

public class CreateProductDto
{
    [Required]
    [StringLength(30)]
    public string ProductCode { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }

    [Required]
    [StringLength(30)]
    public string Unit { get; set; } = string.Empty;

    [Required]
    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal? PurchaseRate { get; set; }

    [Required]
    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal? SellingRate { get; set; }
}