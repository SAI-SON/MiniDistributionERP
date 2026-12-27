using DistributionERP.DTOs.Dashboard;

namespace DistributionERP.Interfaces;

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetSummaryAsync(
        CancellationToken ct);

    Task<IReadOnlyList<WeeklySalesDto>> GetWeeklySalesAsync(
        CancellationToken ct);

    Task<IReadOnlyList<RecentTransactionDto>>
        GetRecentTransactionsAsync(
            CancellationToken ct);
}
