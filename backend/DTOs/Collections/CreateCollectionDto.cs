using System.ComponentModel.DataAnnotations;
using DistributionERP.Enums;

namespace DistributionERP.DTOs.Collections;

public class CreateCollectionDto
{
    [Required]
    public DateOnly? CollectionDate { get; set; }

    [Range(1, int.MaxValue)]
    public int CustomerId { get; set; }

    [Required]
    [Range(typeof(decimal), "0.01", "9999999999999999.99")]
    public decimal? CollectionAmount { get; set; }

    [Required]
    [EnumDataType(typeof(PaymentMode))]
    public PaymentMode? PaymentMode { get; set; }

    [StringLength(300)]
    public string? Remarks { get; set; }
}