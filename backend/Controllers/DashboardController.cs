using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DistributionERP.Common;
using DistributionERP.DTOs.Dashboard;
using DistributionERP.Interfaces;

namespace DistributionERP.Controllers;

[Authorize]
[ApiController]
[Route("api/dashboard")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(
        IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary(
        CancellationToken ct)
    {
        var result = await _dashboardService
            .GetSummaryAsync(ct);

        return Ok(
            ApiResponse<DashboardSummaryDto>.Ok(result));
    }

    [HttpGet("weekly-sales")]
    public async Task<IActionResult> GetWeeklySales(
        CancellationToken ct)
    {
        var result = await _dashboardService
            .GetWeeklySalesAsync(ct);

        return Ok(
            ApiResponse<IReadOnlyList<WeeklySalesDto>>
                .Ok(result));
    }

    [HttpGet("recent-transactions")]
    public async Task<IActionResult> GetRecentTransactions(
        CancellationToken ct)
    {
        var result = await _dashboardService
            .GetRecentTransactionsAsync(ct);

        return Ok(
            ApiResponse<IReadOnlyList<RecentTransactionDto>>
                .Ok(result));
    }
}