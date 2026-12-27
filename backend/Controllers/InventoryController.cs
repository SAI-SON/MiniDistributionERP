using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using DistributionERP.Common;
using DistributionERP.DTOs.Inventory;
using DistributionERP.DTOs.Reports;
using DistributionERP.Interfaces;

namespace DistributionERP.Controllers;

[Authorize]
[ApiController]
[Route("api/inventory")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventoryService;

    public InventoryController(
        IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    [HttpGet("stock")]
    public async Task<IActionResult> GetCurrentStock(
        [FromQuery] ReportFilterDto filters,
        [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
        [FromQuery, Range(1, 100)] int pageSize = 10,
        CancellationToken ct = default)
    {
        var result = await _inventoryService.GetCurrentStockAsync(
            filters, pageNumber, pageSize, ct);

        return Ok(
            ApiResponse<PaginatedResult<CurrentStockDto>>
                .Ok(result));
    }

    [HttpGet("movements")]
    public async Task<IActionResult> GetStockMovements(
        [FromQuery] ReportFilterDto filters,
        [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
        [FromQuery, Range(1, 100)] int pageSize = 10,
        CancellationToken ct = default)
    {
        var result = await _inventoryService
            .GetStockMovementsAsync(
                filters, pageNumber, pageSize, ct);

        return Ok(
            ApiResponse<PaginatedResult<StockMovementDto>>
                .Ok(result));
    }
}