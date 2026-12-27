using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using DistributionERP.Common;
using DistributionERP.DTOs.Categories;
using DistributionERP.Interfaces;

namespace DistributionERP.Controllers;

[Authorize]
[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(
        ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? search = null,
        [FromQuery] bool? isActive = null,
        [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
        [FromQuery, Range(1, 100)] int pageSize = 10,
        CancellationToken ct = default)
    {
        var result = await _categoryService.GetAllAsync(
            search, isActive, pageNumber, pageSize, ct);

        return Ok(
            ApiResponse<PaginatedResult<CategoryResponseDto>>
                .Ok(result));
    }

    [HttpGet("{id:int:min(1)}")]
    public async Task<IActionResult> GetById(
        int id, CancellationToken ct)
    {
        var result = await _categoryService.GetByIdAsync(id, ct);

        if (result is null)
        {
            return NotFound(
                ApiResponse<CategoryResponseDto>.Fail(
                    "Category not found"));
        }

        return Ok(
            ApiResponse<CategoryResponseDto>.Ok(result));
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateCategoryDto request,
        CancellationToken ct)
    {
        var result = await _categoryService.CreateAsync(
            request, ct);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            ApiResponse<CategoryResponseDto>.Ok(
                result, "Category created successfully"));
    }

    [HttpPut("{id:int:min(1)}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateCategoryDto request,
        CancellationToken ct)
    {
        var result = await _categoryService.UpdateAsync(
            id, request, ct);

        return Ok(
            ApiResponse<CategoryResponseDto>.Ok(
                result, "Category updated successfully"));
    }

    [HttpPatch("{id:int:min(1)}/status")]
    public async Task<IActionResult> ChangeStatus(
        int id,
        [FromQuery] bool? isActive,
        CancellationToken ct)
    {
        if (isActive is null)
            return BadRequest(
                ApiResponse<bool>.Fail(
                    "isActive is required"));

        await _categoryService.ChangeStatusAsync(
            id, isActive.Value, ct);

        return Ok(
            ApiResponse<bool>.Ok(
                true, "Category status updated"));
    }
}