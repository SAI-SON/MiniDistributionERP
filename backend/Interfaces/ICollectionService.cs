using DistributionERP.Common;
using DistributionERP.DTOs.Collections;
using DistributionERP.DTOs.Reports;

namespace DistributionERP.Interfaces;

public interface ICollectionService
{
    Task<PaginatedResult<CollectionResponseDto>> GetAllAsync(
        ReportFilterDto filters,
        int pageNumber,
        int pageSize,
        CancellationToken ct);

    Task<CollectionResponseDto?> GetByIdAsync(
        int id,
        CancellationToken ct);

    Task<CollectionResponseDto> CreateAsync(
        CreateCollectionDto request,
        int adminId,
        Guid requestId,
        CancellationToken ct);
}
