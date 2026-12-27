using DistributionERP.Enums;

namespace DistributionERP.DTOs.Reports;

public sealed record CollectionReportDto(
    int Id,
    string ReceiptNumber,
    DateOnly CollectionDate,
    int CustomerId,
    string CustomerName,
    PaymentMode PaymentMode,
    decimal CollectionAmount
);