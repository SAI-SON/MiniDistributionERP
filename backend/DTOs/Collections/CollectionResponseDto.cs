using DistributionERP.Enums;

namespace DistributionERP.DTOs.Collections;

public sealed record CollectionResponseDto(
    int Id,
    string ReceiptNumber,
    DateOnly CollectionDate,
    int CustomerId,
    string CustomerName,
    decimal CollectionAmount,
    decimal OutstandingBefore,
    decimal OutstandingAfter,
    PaymentMode PaymentMode,
    string? Remarks,
    string CreatedByName,
    DateTime CreatedAt
);