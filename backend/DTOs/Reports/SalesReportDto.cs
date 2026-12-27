using DistributionERP.Enums;

namespace DistributionERP.DTOs.Reports;

public sealed record SalesReportDto(
    int Id,
    string InvoiceNumber,
    DateOnly SaleDate,
    int CustomerId,
    string CustomerName,
    PaymentType PaymentType,
    decimal TotalAmount
);