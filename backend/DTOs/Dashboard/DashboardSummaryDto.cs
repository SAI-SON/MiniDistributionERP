namespace DistributionERP.DTOs.Dashboard;

public sealed record DashboardSummaryDto(
    decimal TodaySales,
    decimal TodayPurchases,
    decimal TotalOutstanding,
    int ActiveProductCount
);