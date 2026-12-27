namespace DistributionERP.DTOs.Products;

public sealed record ProductResponseDto(
    int Id,
    string ProductCode,
    string Name,
    int CategoryId,
    string CategoryName,
    string Unit,
    decimal PurchaseRate,
    decimal SellingRate,
    int CurrentStock,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);