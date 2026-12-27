using DistributionERP.Common;
using DistributionERP.DTOs.Categories;

namespace DistributionERP.Interfaces;

public interface ICategoryService
{
    Task<PaginatedResult<CategoryResponseDto>> GetAllAsync(
        string? search,
        bool? isActive,
        int pageNumber,
        int pageSize,
        CancellationToken ct);

    Task<CategoryResponseDto?> GetByIdAsync(
        int id,
        CancellationToken ct);

    Task<CategoryResponseDto> CreateAsync(
        CreateCategoryDto request,
        CancellationToken ct);

    Task<CategoryResponseDto> UpdateAsync(
        int id,
        UpdateCategoryDto request,
        CancellationToken ct);

    Task ChangeStatusAsync(
        int id,
        bool isActive,
        CancellationToken ct);
}
