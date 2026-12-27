using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using DistributionERP.Common;
using DistributionERP.DTOs.Reports;
using DistributionERP.Interfaces;

namespace DistributionERP.Controllers;

[Authorize]
[ApiController]
[Route("api/reports")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(
        IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("purchases")]
    public async Task<IActionResult> GetPurchaseReport(
        [FromQuery] ReportFilterDto filters,
        [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
        [FromQuery, Range(1, 100)] int pageSize = 10,
        CancellationToken ct = default)
    {
        var result = await _reportService.GetPurchaseReportAsync(
            filters, pageNumber, pageSize, ct);

        return Ok(
            ApiResponse<PaginatedResult<PurchaseReportDto>>
                .Ok(result));
    }

    [HttpGet("sales")]
    public async Task<IActionResult> GetSalesReport(
        [FromQuery] ReportFilterDto filters,
        [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
        [FromQuery, Range(1, 100)] int pageSize = 10,
        CancellationToken ct = default)
    {
        var result = await _reportService.GetSalesReportAsync(
            filters, pageNumber, pageSize, ct);

        return Ok(
            ApiResponse<PaginatedResult<SalesReportDto>>
                .Ok(result));
    }

    [HttpGet("stock")]
    public async Task<IActionResult> GetStockReport(
        [FromQuery] ReportFilterDto filters,
        [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
        [FromQuery, Range(1, 100)] int pageSize = 10,
        CancellationToken ct = default)
    {
        var result = await _reportService.GetStockReportAsync(
            filters, pageNumber, pageSize, ct);

        return Ok(
            ApiResponse<PaginatedResult<StockReportDto>>
                .Ok(result));
    }

    [HttpGet("outstanding")]
    public async Task<IActionResult> GetOutstandingReport(
        [FromQuery] ReportFilterDto filters,
        [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
        [FromQuery, Range(1, 100)] int pageSize = 10,
        CancellationToken ct = default)
    {
        var result = await _reportService
            .GetOutstandingReportAsync(
                filters, pageNumber, pageSize, ct);

        return Ok(
            ApiResponse<PaginatedResult<OutstandingReportDto>>
                .Ok(result));
    }

    [HttpGet("collections")]
    public async Task<IActionResult> GetCollectionReport(
        [FromQuery] ReportFilterDto filters,
        [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
        [FromQuery, Range(1, 100)] int pageSize = 10,
        CancellationToken ct = default)
    {
        var result = await _reportService.GetCollectionReportAsync(
            filters, pageNumber, pageSize, ct);

        return Ok(
            ApiResponse<PaginatedResult<CollectionReportDto>>
                .Ok(result));
    }
}