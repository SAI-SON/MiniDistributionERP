using DistributionERP.Common;
using DistributionERP.DTOs.Products;

namespace DistributionERP.Interfaces;

public interface IProductService
{
    Task<PaginatedResult<ProductResponseDto>> GetAllAsync(
        string? search,
        int? categoryId,
        bool? isActive,
        int pageNumber,
        int pageSize,
        CancellationToken ct);

    Task<ProductResponseDto?> GetByIdAsync(
        int id,
        CancellationToken ct);

    Task<ProductResponseDto> CreateAsync(
        CreateProductDto request,
        CancellationToken ct);

    Task<ProductResponseDto> UpdateAsync(
        int id,
        UpdateProductDto request,
        CancellationToken ct);

    Task ChangeStatusAsync(
        int id,
        bool isActive,
        CancellationToken ct);
}
