using System.ComponentModel.DataAnnotations;
using DistributionERP.Enums;

namespace DistributionERP.DTOs.Reports;

public class ReportFilterDto : IValidatableObject
{
    public DateOnly? FromDate { get; set; }

    public DateOnly? ToDate { get; set; }

    [Range(1, int.MaxValue)]
    public int? SupplierId { get; set; }

    [Range(1, int.MaxValue)]
    public int? CustomerId { get; set; }

    [Range(1, int.MaxValue)]
    public int? CategoryId { get; set; }

    [Range(1, int.MaxValue)]
    public int? ProductId { get; set; }

    [EnumDataType(typeof(PaymentType))]
    public PaymentType? PaymentType { get; set; }

    [EnumDataType(typeof(StockMovementType))]
    public StockMovementType? MovementType { get; set; }

    [StringLength(150)]
    public string? Search { get; set; }

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (FromDate.HasValue &&
            ToDate.HasValue &&
            FromDate.Value > ToDate.Value)
        {
            yield return new ValidationResult(
                "From date cannot be greater than to date.",
                new[] { nameof(FromDate), nameof(ToDate) });
        }
    }
}