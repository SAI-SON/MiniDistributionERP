using DistributionERP.Common;
using DistributionERP.DTOs.Customers;

namespace DistributionERP.Interfaces;

public interface ICustomerService
{
    Task<PaginatedResult<CustomerResponseDto>> GetAllAsync(
        string? search,
        bool? isActive,
        int pageNumber,
        int pageSize,
        CancellationToken ct);

    Task<CustomerResponseDto?> GetByIdAsync(
        int id,
        CancellationToken ct);

    Task<CustomerResponseDto> CreateAsync(
        CreateCustomerDto request,
        CancellationToken ct);

    Task<CustomerResponseDto> UpdateAsync(
        int id,
        UpdateCustomerDto request,
        CancellationToken ct);

    Task ChangeStatusAsync(
        int id,
        bool isActive,
        CancellationToken ct);
}
