namespace DistributionERP.DTOs.Reports;

public sealed record StockReportDto(
    int ProductId,
    string ProductCode,
    string ProductName,
    int CategoryId,
    string CategoryName,
    string Unit,
    int CurrentStock
);