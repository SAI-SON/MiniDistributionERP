namespace DistributionERP.DTOs.Purchases;

public sealed record PurchaseLineResponseDto(
    int Id,
    int ProductId,
    string ProductCode,
    string ProductName,
    string Unit,
    int Quantity,
    decimal PurchaseRate,
    decimal LineAmount
);