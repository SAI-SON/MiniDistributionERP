using DistributionERP.Enums;

namespace DistributionERP.DTOs.Sales;

public sealed record SalesResponseDto(
    int Id,
    string InvoiceNumber,
    DateOnly SaleDate,
    int CustomerId,
    string CustomerName,
    PaymentType PaymentType,
    decimal TotalAmount,
    string CreatedByName,
    DateTime CreatedAt,
    IReadOnlyList<SalesLineResponseDto> SalesLines
);