using Microsoft.EntityFrameworkCore;

using DistributionERP.Common;
using DistributionERP.Data;
using DistributionERP.DTOs.Inventory;
using DistributionERP.DTOs.Reports;
using DistributionERP.Interfaces;

namespace DistributionERP.Services;

public class InventoryService : IInventoryService
{
    private readonly AppDbContext _context;

    public InventoryService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PaginatedResult<CurrentStockDto>>
        GetCurrentStockAsync(
            ReportFilterDto filters,
            int pageNumber,
            int pageSize,
            CancellationToken ct)
    {
        var query = _context.Products.AsNoTracking();

        if (filters.CategoryId.HasValue)
            query = query.Where(x =>
                x.CategoryId == filters.CategoryId.Value);

        if (filters.ProductId.HasValue)
            query = query.Where(x =>
                x.Id == filters.ProductId.Value);

        if (!string.IsNullOrWhiteSpace(filters.Search))
        {
            var search = filters.Search.Trim().ToLowerInvariant();

            query = query.Where(x =>
                x.Name.ToLower().Contains(search) ||
                x.ProductCode.ToLower().Contains(search));
        }

        var result = query
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Id)
            .Select(x => new CurrentStockDto(
                x.Id,
                x.ProductCode,
                x.Name,
                x.CategoryId,
                x.Category.Name,
                x.Unit,
                x.PurchaseRate,
                x.SellingRate,
                x.CurrentStock,
                x.IsActive));

        return await ServiceSupport.PaginateAsync(
            result, pageNumber, pageSize, ct);
    }

    public async Task<PaginatedResult<StockMovementDto>>
        GetStockMovementsAsync(
            ReportFilterDto filters,
            int pageNumber,
            int pageSize,
            CancellationToken ct)
    {
        var query = _context.StockMovements.AsNoTracking();

        if (filters.ProductId.HasValue)
            query = query.Where(x =>
                x.ProductId == filters.ProductId.Value);

        if (filters.CategoryId.HasValue)
            query = query.Where(x =>
                x.Product.CategoryId == filters.CategoryId.Value);

        if (filters.MovementType.HasValue)
            query = query.Where(x =>
                x.MovementType == filters.MovementType.Value);

        if (filters.FromDate.HasValue)
            query = query.Where(x =>
                x.MovementDate >= filters.FromDate.Value);

        if (filters.ToDate.HasValue)
            query = query.Where(x =>
                x.MovementDate <= filters.ToDate.Value);

        var result = query
            .OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id)
            .Select(x => new StockMovementDto(
                x.Id,
                x.ProductId,
                x.Product.ProductCode,
                x.Product.Name,
                x.MovementType,
                x.PurchaseLineId.HasValue
                    ? x.PurchaseLine!.Purchase.PurchaseNumber
                    : x.SalesLine!.Sale.InvoiceNumber,
                x.Quantity,
                x.StockBefore,
                x.StockAfter,
                x.MovementDate,
                x.CreatedAt));

        return await ServiceSupport.PaginateAsync(
            result, pageNumber, pageSize, ct);
    }
}
