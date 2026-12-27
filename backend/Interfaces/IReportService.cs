using DistributionERP.Common;
using DistributionERP.DTOs.Reports;

namespace DistributionERP.Interfaces;

public interface IReportService
{
    Task<PaginatedResult<PurchaseReportDto>>
        GetPurchaseReportAsync(
            ReportFilterDto filters,
            int pageNumber,
            int pageSize,
            CancellationToken ct);

    Task<PaginatedResult<SalesReportDto>>
        GetSalesReportAsync(
            ReportFilterDto filters,
            int pageNumber,
            int pageSize,
            CancellationToken ct);

    Task<PaginatedResult<StockReportDto>>
        GetStockReportAsync(
            ReportFilterDto filters,
            int pageNumber,
            int pageSize,
            CancellationToken ct);

    Task<PaginatedResult<OutstandingReportDto>>
        GetOutstandingReportAsync(
            ReportFilterDto filters,
            int pageNumber,
            int pageSize,
            CancellationToken ct);

    Task<PaginatedResult<CollectionReportDto>>
        GetCollectionReportAsync(
            ReportFilterDto filters,
            int pageNumber,
            int pageSize,
            CancellationToken ct);
}
