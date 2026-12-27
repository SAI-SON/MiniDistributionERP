using System.Data;
using Microsoft.EntityFrameworkCore;

using DistributionERP.Common;
using DistributionERP.Data;
using DistributionERP.DTOs.Reports;
using DistributionERP.Enums;
using DistributionERP.Interfaces;

namespace DistributionERP.Services;

public class ReportService : IReportService
{
    private readonly AppDbContext _context;

    public ReportService(AppDbContext context)
    {
        _context = context;
    }

    private async Task<PaginatedResult<T>> CreateReportAsync<T>(
        IQueryable<T> query,
        decimal totalAmount,
        int pageNumber,
        int pageSize,
        CancellationToken ct)
    {
        var result = await ServiceSupport.PaginateAsync(
            query, pageNumber, pageSize, ct);

        return new PaginatedResult<T>(
            result.Items,
            result.TotalCount,
            result.PageNumber,
            result.PageSize)
        {
            TotalAmount = totalAmount
        };
    }

    // Purchase register
    public async Task<PaginatedResult<PurchaseReportDto>>
        GetPurchaseReportAsync(
            ReportFilterDto filters,
            int pageNumber,
            int pageSize,
            CancellationToken ct)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.RepeatableRead, ct);

        var query = TransactionSupport.FilterPurchases(
            _context.PurchaseHeaders.AsNoTracking(),
            filters);

        decimal total = await query.SumAsync(
            x => (decimal?)x.TotalAmount, ct) ?? 0m;

        var rows = query
            .OrderByDescending(x => x.PurchaseDate)
            .ThenByDescending(x => x.Id)
            .Select(x => new PurchaseReportDto(
                x.Id,
                x.PurchaseNumber,
                x.PurchaseDate,
                x.SupplierId,
                x.Supplier.Name,
                x.SupplierInvoiceReference,
                x.TotalAmount));

        var result = await CreateReportAsync(
            rows, total, pageNumber, pageSize, ct);

        await transaction.CommitAsync(ct);

        return result;
    }

    // Sales register
    public async Task<PaginatedResult<SalesReportDto>>
        GetSalesReportAsync(
            ReportFilterDto filters,
            int pageNumber,
            int pageSize,
            CancellationToken ct)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.RepeatableRead, ct);

        var query = TransactionSupport.FilterSales(
            _context.SalesHeaders.AsNoTracking(),
            filters);

        decimal total = await query.SumAsync(
            x => (decimal?)x.TotalAmount, ct) ?? 0m;

        var rows = query
            .OrderByDescending(x => x.SaleDate)
            .ThenByDescending(x => x.Id)
            .Select(x => new SalesReportDto(
                x.Id,
                x.InvoiceNumber,
                x.SaleDate,
                x.CustomerId,
                x.Customer.ShopName,
                x.PaymentType,
                x.TotalAmount));

        var result = await CreateReportAsync(
            rows, total, pageNumber, pageSize, ct);

        await transaction.CommitAsync(ct);

        return result;
    }

    // Stock report
    public async Task<PaginatedResult<StockReportDto>>
        GetStockReportAsync(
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

        var rows = query
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Id)
            .Select(x => new StockReportDto(
                x.Id,
                x.ProductCode,
                x.Name,
                x.CategoryId,
                x.Category.Name,
                x.Unit,
                x.CurrentStock));

        return await ServiceSupport.PaginateAsync(
            rows, pageNumber, pageSize, ct);
    }

    // Customer outstanding report
    public async Task<PaginatedResult<OutstandingReportDto>>
        GetOutstandingReportAsync(
            ReportFilterDto filters,
            int pageNumber,
            int pageSize,
            CancellationToken ct)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.RepeatableRead, ct);

        var query = _context.Customers.AsNoTracking();

        if (filters.CustomerId.HasValue)
            query = query.Where(x =>
                x.Id == filters.CustomerId.Value);

        decimal total = await query.SumAsync(
            x => (decimal?)x.OutstandingBalance, ct) ?? 0m;

        var rows = query
            .OrderByDescending(x => x.OutstandingBalance)
            .ThenBy(x => x.Id)
            .Select(x => new OutstandingReportDto(
                x.Id,
                x.CustomerCode,
                x.ShopName,

                x.Sales
                    .Where(s => s.PaymentType == PaymentType.Credit)
                    .Sum(s => (decimal?)s.TotalAmount) ?? 0m,

                x.Collections
                    .Sum(c => (decimal?)c.CollectionAmount) ?? 0m,

                x.OutstandingBalance));

        var result = await CreateReportAsync(
            rows, total, pageNumber, pageSize, ct);

        await transaction.CommitAsync(ct);

        return result;
    }

    // Collection register
    public async Task<PaginatedResult<CollectionReportDto>>
        GetCollectionReportAsync(
            ReportFilterDto filters,
            int pageNumber,
            int pageSize,
            CancellationToken ct)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.RepeatableRead, ct);

        var query = TransactionSupport.FilterCollections(
            _context.Collections.AsNoTracking(),
            filters);

        decimal total = await query.SumAsync(
            x => (decimal?)x.CollectionAmount, ct) ?? 0m;

        var rows = query
            .OrderByDescending(x => x.CollectionDate)
            .ThenByDescending(x => x.Id)
            .Select(x => new CollectionReportDto(
                x.Id,
                x.ReceiptNumber,
                x.CollectionDate,
                x.CustomerId,
                x.Customer.ShopName,
                x.PaymentMode,
                x.CollectionAmount));

        var result = await CreateReportAsync(
            rows, total, pageNumber, pageSize, ct);

        await transaction.CommitAsync(ct);

        return result;
    }
}
