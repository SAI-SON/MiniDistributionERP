namespace DistributionERP.DTOs.Inventory;

public sealed record CurrentStockDto(
    int ProductId,
    string ProductCode,
    string ProductName,
    int CategoryId,
    string CategoryName,
    string Unit,
    decimal PurchaseRate,
    decimal SellingRate,
    int CurrentStock,
    bool IsActive
);