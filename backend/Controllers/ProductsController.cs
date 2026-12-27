using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using DistributionERP.Common;
using DistributionERP.DTOs.Products;
using DistributionERP.Interfaces;

namespace DistributionERP.Controllers;

[Authorize]
[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(
        IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? search = null,
        [FromQuery] int? categoryId = null,
        [FromQuery] bool? isActive = null,
        [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
        [FromQuery, Range(1, 100)] int pageSize = 10,
        CancellationToken ct = default)
    {
        var result = await _productService.GetAllAsync(
            search, categoryId, isActive,
            pageNumber, pageSize, ct);

        return Ok(
            ApiResponse<PaginatedResult<ProductResponseDto>>
                .Ok(result));
    }

    [HttpGet("{id:int:min(1)}")]
    public async Task<IActionResult> GetById(
        int id, CancellationToken ct)
    {
        var result = await _productService.GetByIdAsync(id, ct);

        if (result is null)
            return NotFound(
                ApiResponse<ProductResponseDto>.Fail(
                    "Product not found"));

        return Ok(
            ApiResponse<ProductResponseDto>.Ok(result));
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateProductDto request,
        CancellationToken ct)
    {
        var result = await _productService.CreateAsync(
            request, ct);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            ApiResponse<ProductResponseDto>.Ok(
                result, "Product created successfully"));
    }

    [HttpPut("{id:int:min(1)}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateProductDto request,
        CancellationToken ct)
    {
        var result = await _productService.UpdateAsync(
            id, request, ct);

        return Ok(
            ApiResponse<ProductResponseDto>.Ok(
                result, "Product updated successfully"));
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

        await _productService.ChangeStatusAsync(
            id, isActive.Value, ct);

        return Ok(
            ApiResponse<bool>.Ok(
                true, "Product status updated"));
    }
}