using DistributionERP.Common;
using DistributionERP.DTOs.Suppliers;

namespace DistributionERP.Interfaces;

public interface ISupplierService
{
    Task<PaginatedResult<SupplierResponseDto>> GetAllAsync(
        string? search,
        bool? isActive,
        int pageNumber,
        int pageSize,
        CancellationToken ct);

    Task<SupplierResponseDto?> GetByIdAsync(
        int id,
        CancellationToken ct);

    Task<SupplierResponseDto> CreateAsync(
        CreateSupplierDto request,
        CancellationToken ct);

    Task<SupplierResponseDto> UpdateAsync(
        int id,
        UpdateSupplierDto request,
        CancellationToken ct);

    Task ChangeStatusAsync(
        int id,
        bool isActive,
        CancellationToken ct);
}
