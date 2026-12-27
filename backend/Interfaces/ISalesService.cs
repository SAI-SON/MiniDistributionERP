using DistributionERP.Common;
using DistributionERP.DTOs.Sales;
using DistributionERP.DTOs.Reports;

namespace DistributionERP.Interfaces;

public interface ISalesService
{
    Task<PaginatedResult<SalesResponseDto>> GetAllAsync(
        ReportFilterDto filters,
        int pageNumber,
        int pageSize,
        CancellationToken ct);

    Task<SalesResponseDto?> GetByIdAsync(
        int id,
        CancellationToken ct);

    Task<SalesResponseDto> CreateAsync(
        CreateSaleDto request,
        int adminId,
        Guid requestId,
        CancellationToken ct);
}
