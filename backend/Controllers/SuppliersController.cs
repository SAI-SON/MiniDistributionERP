using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using DistributionERP.Common;
using DistributionERP.DTOs.Suppliers;
using DistributionERP.Interfaces;

namespace DistributionERP.Controllers;

[Authorize]
[ApiController]
[Route("api/suppliers")]
public class SuppliersController : ControllerBase
{
    private readonly ISupplierService _supplierService;

    public SuppliersController(
        ISupplierService supplierService)
    {
        _supplierService = supplierService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? search = null,
        [FromQuery] bool? isActive = null,
        [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
        [FromQuery, Range(1, 100)] int pageSize = 10,
        CancellationToken ct = default)
    {
        var result = await _supplierService.GetAllAsync(
            search, isActive, pageNumber, pageSize, ct);

        return Ok(
            ApiResponse<PaginatedResult<SupplierResponseDto>>
                .Ok(result));
    }

    [HttpGet("{id:int:min(1)}")]
    public async Task<IActionResult> GetById(
        int id, CancellationToken ct)
    {
        var result = await _supplierService.GetByIdAsync(id, ct);

        if (result is null)
            return NotFound(
                ApiResponse<SupplierResponseDto>.Fail(
                    "Supplier not found"));

        return Ok(
            ApiResponse<SupplierResponseDto>.Ok(result));
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateSupplierDto request,
        CancellationToken ct)
    {
        var result = await _supplierService.CreateAsync(
            request, ct);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            ApiResponse<SupplierResponseDto>.Ok(
                result, "Supplier created successfully"));
    }

    [HttpPut("{id:int:min(1)}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateSupplierDto request,
        CancellationToken ct)
    {
        var result = await _supplierService.UpdateAsync(
            id, request, ct);

        return Ok(
            ApiResponse<SupplierResponseDto>.Ok(
                result, "Supplier updated successfully"));
    }

    [HttpPatch("{id:int:min(1)}/status")]
    public async Task<IActionResult> ChangeStatus(
        int id,
        [FromQuery] bool? isActive,
        CancellationToken ct)
    {
        if (isActive is null)
            return BadRequest(
                ApiResponse<bool>.Fail("isActive is required"));

        await _supplierService.ChangeStatusAsync(
            id, isActive.Value, ct);

        return Ok(
            ApiResponse<bool>.Ok(
                true, "Supplier status updated"));
    }
}