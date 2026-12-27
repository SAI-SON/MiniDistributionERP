using System.ComponentModel.DataAnnotations;

namespace DistributionERP.DTOs.Purchases;

public class CreatePurchaseDto
{
    [Required]
    public DateOnly? PurchaseDate { get; set; }

    [Range(1, int.MaxValue)]
    public int SupplierId { get; set; }

    [Required]
    [StringLength(100)]
    public string SupplierInvoiceReference { get; set; }
        = string.Empty;

    [Required]
    [MinLength(1)]
    public List<CreatePurchaseLineDto> PurchaseLines { get; set; }
        = new();
}