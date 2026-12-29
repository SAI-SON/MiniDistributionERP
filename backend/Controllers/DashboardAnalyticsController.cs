using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using DistributionERP.Common;
using DistributionERP.Services;
using DistributionERP.DTOs.Dashboard;

namespace DistributionERP.Controllers;

[ApiController]
[Authorize]
[Route("api/dashboard/analytics")]
public class DashboardAnalyticsController : ControllerBase
{
    private readonly DashboardAnalyticsService _service;

    public DashboardAnalyticsController(
        DashboardAnalyticsService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get(
        [FromQuery] DateOnly? fromDate,
        [FromQuery] DateOnly? toDate,
        CancellationToken ct)
    {
        // Indian Standard Time

        var today = DateOnly.FromDateTime(
            DateTime.UtcNow.AddMinutes(330));

        var end = toDate ?? today;

        var start = fromDate ?? end.AddDays(-6);

        var result = await _service.GetAsync(
            start, end, ct);

        return Ok(
            ApiResponse<DashboardAnalyticsDto>.Ok(
                result,
                "Dashboard analytics loaded."
            )
        );
    }
}