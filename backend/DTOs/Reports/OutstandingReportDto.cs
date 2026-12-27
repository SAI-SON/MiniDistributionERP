namespace DistributionERP.DTOs.Reports;

public sealed record OutstandingReportDto(
    int CustomerId,
    string CustomerCode,
    string ShopName,
    decimal TotalCreditSales,
    decimal TotalCollections,
    decimal OutstandingBalance
);