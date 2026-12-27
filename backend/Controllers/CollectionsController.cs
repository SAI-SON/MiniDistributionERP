using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using DistributionERP.Common;
using DistributionERP.DTOs.Collections;
using DistributionERP.DTOs.Reports;
using DistributionERP.Interfaces;

namespace DistributionERP.Controllers;

[Authorize]
[ApiController]
[Route("api/collections")]
public class CollectionsController : ControllerBase
{
    private readonly ICollectionService _collectionService;

    public CollectionsController(
        ICollectionService collectionService)
    {
        _collectionService = collectionService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] ReportFilterDto filters,
        [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
        [FromQuery, Range(1, 100)] int pageSize = 10,
        CancellationToken ct = default)
    {
        var result = await _collectionService.GetAllAsync(
            filters, pageNumber, pageSize, ct);

        return Ok(
            ApiResponse<PaginatedResult<CollectionResponseDto>>
                .Ok(result));
    }

    [HttpGet("{id:int:min(1)}")]
    public async Task<IActionResult> GetById(
        int id, CancellationToken ct)
    {
        var result = await _collectionService.GetByIdAsync(id, ct);

        if (result is null)
            return NotFound(
                ApiResponse<CollectionResponseDto>.Fail(
                    "Collection receipt not found"));

        return Ok(
            ApiResponse<CollectionResponseDto>.Ok(result));
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateCollectionDto request,
        [FromHeader(Name = "Idempotency-Key")] Guid? requestId,
        CancellationToken ct)
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out int adminId))
            return Unauthorized();

        if (requestId is null || requestId == Guid.Empty)
            return BadRequest(
                ApiResponse<CollectionResponseDto>.Fail(
                    "A valid Idempotency-Key is required"));

        var result = await _collectionService.CreateAsync(
            request, adminId, requestId.Value, ct);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            ApiResponse<CollectionResponseDto>.Ok(
                result, "Collection completed successfully"));
    }
}