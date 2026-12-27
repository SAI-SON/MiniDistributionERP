using DistributionERP.Enums;

namespace DistributionERP.DTOs.Inventory;

public sealed record StockMovementDto(
    int Id,
    int ProductId,
    string ProductCode,
    string ProductName,
    StockMovementType MovementType,
    string ReferenceNumber,
    int Quantity,
    int StockBefore,
    int StockAfter,
    DateOnly MovementDate,
    DateTime CreatedAt
);