using DistributionERP.Common;
using DistributionERP.DTOs.Purchases;
using DistributionERP.DTOs.Reports;

namespace DistributionERP.Interfaces;

public interface IPurchaseService
{
    Task<PaginatedResult<PurchaseResponseDto>> GetAllAsync(
        ReportFilterDto filters,
        int pageNumber,
        int pageSize,
        CancellationToken ct);

    Task<PurchaseResponseDto?> GetByIdAsync(
        int id,
        CancellationToken ct);

    Task<PurchaseResponseDto> CreateAsync(
        CreatePurchaseDto request,
        int adminId,
        Guid requestId,
        CancellationToken ct);
}
