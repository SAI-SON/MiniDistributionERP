namespace DistributionERP.DTOs.Sales;

public sealed record SalesLineResponseDto(
    int Id,
    int ProductId,
    string ProductCode,
    string ProductName,
    string Unit,
    int Quantity,
    decimal SellingRate,
    decimal LineAmount
);