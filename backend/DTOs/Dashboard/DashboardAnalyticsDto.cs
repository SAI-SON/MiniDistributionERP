namespace DistributionERP.DTOs.Dashboard;

public record DashboardMetricsDto(
    decimal TotalSales,
    decimal TotalPurchases,
    decimal TotalCollections,
    decimal CashSales,
    decimal CreditSales,
    decimal Outstanding,
    int ActiveProducts,
    int OutOfStock
);

public record DailyAnalyticsDto(
    DateOnly Date,
    decimal Sales,
    decimal Purchases,
    decimal Collections
);

public record TopProductDto(
    int ProductId,
    string Name,
    int Quantity,
    string Unit,
    decimal Amount
);

public record CategoryAnalyticsDto(
    string Name,
    decimal Amount
);

public record SupplierAnalyticsDto(
    string Name,
    decimal Amount
);

public record OutstandingCustomerDto(
    int Id,
    string Name,
    decimal Outstanding
);

public record InventoryAlertDto(
    int Id,
    string Name,
    int Stock,
    string Unit
);

public record AnalyticsRecentTransactionDto(
    string Type,
    string Reference,
    DateOnly Date,
    DateTime CreatedAt,
    string Party,
    decimal Amount
);

public record DashboardAnalyticsDto(
    DateOnly FromDate,
    DateOnly ToDate,
    DashboardMetricsDto Metrics,
    List<DailyAnalyticsDto> DailyAnalytics,
    List<TopProductDto> TopProducts,
    List<CategoryAnalyticsDto> CategorySales,
    List<SupplierAnalyticsDto> TopSuppliers,
    List<OutstandingCustomerDto> OutstandingCustomers,
    List<InventoryAlertDto> InventoryAlerts,
    List<AnalyticsRecentTransactionDto> RecentTransactions
);