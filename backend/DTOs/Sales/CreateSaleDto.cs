using System.ComponentModel.DataAnnotations;
using DistributionERP.Enums;

namespace DistributionERP.DTOs.Sales;

public class CreateSaleDto
{
    [Required]
    public DateOnly? SaleDate { get; set; }

    [Range(1, int.MaxValue)]
    public int CustomerId { get; set; }

    [Required]
    [EnumDataType(typeof(PaymentType))]
    public PaymentType? PaymentType { get; set; }

    [Required]
    [MinLength(1)]
    public List<CreateSalesLineDto> SalesLines { get; set; }
        = new();
}