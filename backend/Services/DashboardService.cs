using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Data;

using DistributionERP.Data;
using DistributionERP.DTOs.Dashboard;
using DistributionERP.Interfaces;

namespace DistributionERP.Services;

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _context;

    public DashboardService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardSummaryDto> GetSummaryAsync(
        CancellationToken ct)
    {
        var today = ServiceSupport.Today();

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.RepeatableRead, ct);

        decimal todaySales = await _context.SalesHeaders
            .Where(x => x.SaleDate == today)
            .SumAsync(x => (decimal?)x.TotalAmount, ct) ?? 0m;

        decimal todayPurchases = await _context.PurchaseHeaders
            .Where(x => x.PurchaseDate == today)
            .SumAsync(x => (decimal?)x.TotalAmount, ct) ?? 0m;

        decimal outstanding = await _context.Customers
            .SumAsync(
                x => (decimal?)x.OutstandingBalance, ct) ?? 0m;

        int activeProducts = await _context.Products
            .CountAsync(x => x.IsActive, ct);

        await transaction.CommitAsync(ct);

        return new DashboardSummaryDto(
            todaySales,
            todayPurchases,
            outstanding,
            activeProducts);
    }

    public async Task<IReadOnlyList<WeeklySalesDto>>
        GetWeeklySalesAsync(CancellationToken ct)
    {
        var today = ServiceSupport.Today();
        var startDate = today.AddDays(-6);

        var sales = await _context.SalesHeaders
            .AsNoTracking()
            .Where(x =>
                x.SaleDate >= startDate &&
                x.SaleDate <= today)
            .GroupBy(x => x.SaleDate)
            .Select(g => new
            {
                Date = g.Key,
                Total = g.Sum(x => x.TotalAmount)
            })
            .ToListAsync(ct);

        var result = new List<WeeklySalesDto>();

        for (int i = 0; i < 7; i++)
        {
            var date = startDate.AddDays(i);

            decimal amount = sales
                .FirstOrDefault(x => x.Date == date)
                ?.Total ?? 0m;

            result.Add(new WeeklySalesDto(
                date,
                date.ToString("ddd", CultureInfo.InvariantCulture),
                amount));
        }

        return result;
    }

    public async Task<IReadOnlyList<RecentTransactionDto>>
        GetRecentTransactionsAsync(CancellationToken ct)
    {
        var purchases = await _context.PurchaseHeaders
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id)
            .Take(10)
            .Select(x => new RecentTransactionDto(
                x.Id,
                x.PurchaseNumber,
                "Purchase",
                x.PurchaseDate,
                x.Supplier.Name,
                x.TotalAmount,
                x.CreatedAt))
            .ToListAsync(ct);

        var sales = await _context.SalesHeaders
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id)
            .Take(10)
            .Select(x => new RecentTransactionDto(
                x.Id,
                x.InvoiceNumber,
                "Sale",
                x.SaleDate,
                x.Customer.ShopName,
                x.TotalAmount,
                x.CreatedAt))
            .ToListAsync(ct);

        var collections = await _context.Collections
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id)
            .Take(10)
            .Select(x => new RecentTransactionDto(
                x.Id,
                x.ReceiptNumber,
                "Collection",
                x.CollectionDate,
                x.Customer.ShopName,
                x.CollectionAmount,
                x.CreatedAt))
            .ToListAsync(ct);

        return purchases
            .Concat(sales)
            .Concat(collections)
            .OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id)
            .Take(10)
            .ToList();
    }
}
