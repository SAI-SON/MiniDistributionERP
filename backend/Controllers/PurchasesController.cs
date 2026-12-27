using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using DistributionERP.Common;
using DistributionERP.DTOs.Purchases;
using DistributionERP.DTOs.Reports;
using DistributionERP.Interfaces;

namespace DistributionERP.Controllers;

[Authorize]
[ApiController]
[Route("api/purchases")]
public class PurchasesController : ControllerBase
{
    private readonly IPurchaseService _purchaseService;

    public PurchasesController(
        IPurchaseService purchaseService)
    {
        _purchaseService = purchaseService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] ReportFilterDto filters,
        [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
        [FromQuery, Range(1, 100)] int pageSize = 10,
        CancellationToken ct = default)
    {
        var result = await _purchaseService.GetAllAsync(
            filters, pageNumber, pageSize, ct);

        return Ok(
            ApiResponse<PaginatedResult<PurchaseResponseDto>>
                .Ok(result));
    }

    [HttpGet("{id:int:min(1)}")]
    public async Task<IActionResult> GetById(
        int id, CancellationToken ct)
    {
        var result = await _purchaseService.GetByIdAsync(id, ct);

        if (result is null)
            return NotFound(
                ApiResponse<PurchaseResponseDto>.Fail(
                    "Purchase not found"));

        return Ok(
            ApiResponse<PurchaseResponseDto>.Ok(result));
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreatePurchaseDto request,
        [FromHeader(Name = "Idempotency-Key")] Guid? requestId,
        CancellationToken ct)
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out int adminId))
            return Unauthorized();

        if (requestId is null || requestId == Guid.Empty)
            return BadRequest(
                ApiResponse<PurchaseResponseDto>.Fail(
                    "A valid Idempotency-Key is required"));

        var result = await _purchaseService.CreateAsync(
            request, adminId, requestId.Value, ct);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            ApiResponse<PurchaseResponseDto>.Ok(
                result, "Purchase completed successfully"));
    }
}