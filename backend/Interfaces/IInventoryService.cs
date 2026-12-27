using DistributionERP.Common;
using DistributionERP.DTOs.Inventory;
using DistributionERP.DTOs.Reports;

namespace DistributionERP.Interfaces;

public interface IInventoryService
{
    Task<PaginatedResult<CurrentStockDto>> GetCurrentStockAsync(
        ReportFilterDto filters,
        int pageNumber,
        int pageSize,
        CancellationToken ct);

    Task<PaginatedResult<StockMovementDto>> GetStockMovementsAsync(
        ReportFilterDto filters,
        int pageNumber,
        int pageSize,
        CancellationToken ct);
}
