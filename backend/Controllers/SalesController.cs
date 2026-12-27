using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using DistributionERP.Common;
using DistributionERP.DTOs.Sales;
using DistributionERP.DTOs.Reports;
using DistributionERP.Interfaces;

namespace DistributionERP.Controllers;

[Authorize]
[ApiController]
[Route("api/sales")]
public class SalesController : ControllerBase
{
    private readonly ISalesService _salesService;

    public SalesController(
        ISalesService salesService)
    {
        _salesService = salesService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] ReportFilterDto filters,
        [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
        [FromQuery, Range(1, 100)] int pageSize = 10,
        CancellationToken ct = default)
    {
        var result = await _salesService.GetAllAsync(
            filters, pageNumber, pageSize, ct);

        return Ok(
            ApiResponse<PaginatedResult<SalesResponseDto>>
                .Ok(result));
    }

    [HttpGet("{id:int:min(1)}")]
    public async Task<IActionResult> GetById(
        int id, CancellationToken ct)
    {
        var result = await _salesService.GetByIdAsync(id, ct);

        if (result is null)
            return NotFound(
                ApiResponse<SalesResponseDto>.Fail(
                    "Sales invoice not found"));

        return Ok(
            ApiResponse<SalesResponseDto>.Ok(result));
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateSaleDto request,
        [FromHeader(Name = "Idempotency-Key")] Guid? requestId,
        CancellationToken ct)
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out int adminId))
            return Unauthorized();

        if (requestId is null || requestId == Guid.Empty)
            return BadRequest(
                ApiResponse<SalesResponseDto>.Fail(
                    "A valid Idempotency-Key is required"));

        var result = await _salesService.CreateAsync(
            request, adminId, requestId.Value, ct);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            ApiResponse<SalesResponseDto>.Ok(
                result, "Sale completed successfully"));
    }
}