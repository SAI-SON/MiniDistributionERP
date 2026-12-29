using System.Data;
using Microsoft.EntityFrameworkCore;

using DistributionERP.Data;
using DistributionERP.Models;
using DistributionERP.Enums;
using DistributionERP.Exceptions;
using DistributionERP.DTOs.Dashboard;

namespace DistributionERP.Services;

public class DashboardAnalyticsService
{
    private readonly AppDbContext _context;

    public DashboardAnalyticsService(
        AppDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardAnalyticsDto> GetAsync(
        DateOnly fromDate,
        DateOnly toDate,
        CancellationToken ct)
    {
        if (fromDate > toDate)
        {
            throw new BusinessRuleException(
                "From date cannot be greater than to date.");
        }

        if (toDate.DayNumber - fromDate.DayNumber > 365)
        {
            throw new BusinessRuleException(
                "Select a date range within 366 days.");
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.RepeatableRead, ct);

        // =====================================
        // Filter Transactions
        // =====================================

        var sales = _context.Set<SalesHeader>()
            .AsNoTracking()
            .Where(x =>
                x.SaleDate >= fromDate &&
                x.SaleDate <= toDate);

        var purchases = _context.Set<PurchaseHeader>()
            .AsNoTracking()
            .Where(x =>
                x.PurchaseDate >= fromDate &&
                x.PurchaseDate <= toDate);

        var collections = _context.Set<Collection>()
            .AsNoTracking()
            .Where(x =>
                x.CollectionDate >= fromDate &&
                x.CollectionDate <= toDate);

        // =====================================
        // Sales Analysis
        // =====================================

        var salesByDay = await sales
            .GroupBy(x => x.SaleDate)
            .Select(g => new
            {
                Date = g.Key,

                Total = g.Sum(x => x.TotalAmount),

                Cash = g.Sum(x =>
                    x.PaymentType == PaymentType.Cash
                        ? x.TotalAmount
                        : 0m),

                Credit = g.Sum(x =>
                    x.PaymentType == PaymentType.Credit
                        ? x.TotalAmount
                        : 0m)
            })
            .ToDictionaryAsync(x => x.Date, ct);

        // =====================================
        // Purchase Analysis
        // =====================================

        var purchaseByDay = await purchases
            .GroupBy(x => x.PurchaseDate)
            .Select(g => new
            {
                Date = g.Key,
                Amount = g.Sum(x => x.TotalAmount)
            })
            .ToDictionaryAsync(x => x.Date, ct);

        // =====================================
        // Collection Analysis
        // =====================================

        var collectionByDay = await collections
            .GroupBy(x => x.CollectionDate)
            .Select(g => new
            {
                Date = g.Key,
                Amount = g.Sum(x => x.CollectionAmount)
            })
            .ToDictionaryAsync(x => x.Date, ct);

        // =====================================
        // Current Customers and Products
        // =====================================

        var customers = _context.Set<Customer>()
            .AsNoTracking();

        var products = _context.Set<Product>()
            .AsNoTracking()
            .Where(x => x.IsActive);

        var outstanding = await customers
            .SumAsync(x => (decimal?)x.OutstandingBalance, ct) ?? 0m;

        var activeProducts = await products
            .CountAsync(ct);

        var outOfStock = await products
            .CountAsync(x => x.CurrentStock == 0, ct);

        // =====================================
        // Dashboard Cards
        // =====================================

        var metrics = new DashboardMetricsDto(
            salesByDay.Values.Sum(x => x.Total),
            purchaseByDay.Values.Sum(x => x.Amount),
            collectionByDay.Values.Sum(x => x.Amount),
            salesByDay.Values.Sum(x => x.Cash),
            salesByDay.Values.Sum(x => x.Credit),
            outstanding,
            activeProducts,
            outOfStock
        );

        // =====================================
        // Daily Sales and Purchase Chart
        // =====================================

        var dailyAnalytics =
            new List<DailyAnalyticsDto>();

        for (
            int i = 0;
            i <= toDate.DayNumber - fromDate.DayNumber;
            i++)
        {
            var date = fromDate.AddDays(i);

            salesByDay.TryGetValue(
                date, out var sale);

            purchaseByDay.TryGetValue(
                date, out var purchase);

            collectionByDay.TryGetValue(
                date, out var collection);

            dailyAnalytics.Add(
                new DailyAnalyticsDto(
                    date,
                    sale?.Total ?? 0m,
                    purchase?.Amount ?? 0m,
                    collection?.Amount ?? 0m
                ));
        }

        // =====================================
        // Top Selling Products
        // =====================================

        var salesLines = _context.Set<SalesLine>()
            .AsNoTracking()
            .Where(x =>
                x.Sale.SaleDate >= fromDate &&
                x.Sale.SaleDate <= toDate);

        var topProducts = (await salesLines
            .GroupBy(x => new
            {
                x.ProductId,
                x.Product.Name,
                x.Product.Unit
            })
            .Select(g => new
            {
                g.Key.ProductId,
                g.Key.Name,
                Quantity = g.Sum(x => x.Quantity),
                g.Key.Unit,
                Amount = g.Sum(x => x.LineAmount)
            })
            .OrderByDescending(x => x.Amount)
            .ThenBy(x => x.ProductId)
            .Take(5)
            .ToListAsync(ct))
            .Select(x => new TopProductDto(
                x.ProductId,
                x.Name,
                x.Quantity,
                x.Unit,
                x.Amount
            ))
            .ToList();

        // =====================================
        // Category-wise Sales
        // =====================================

        var categorySales = (await salesLines
            .GroupBy(x => x.Product.Category.Name)
            .Select(g => new
            {
                Name = g.Key,
                Amount = g.Sum(x => x.LineAmount)
            })
            .OrderByDescending(x => x.Amount)
            .ToListAsync(ct))
            .Select(x => new CategoryAnalyticsDto(
                x.Name,
                x.Amount
            ))
            .ToList();

        // =====================================
        // Supplier Analysis
        // =====================================

        var topSuppliers = (await purchases
            .GroupBy(x => new
            {
                x.SupplierId,
                x.Supplier.Name
            })
            .Select(g => new
            {
                g.Key.Name,
                Amount = g.Sum(x => x.TotalAmount)
            })
            .OrderByDescending(x => x.Amount)
            .Take(5)
            .ToListAsync(ct))
            .Select(x => new SupplierAnalyticsDto(
                x.Name,
                x.Amount
            ))
            .ToList();

        // =====================================
        // Customer Outstanding
        // =====================================

        var outstandingCustomers = await customers
            .Where(x => x.OutstandingBalance > 0)
            .OrderByDescending(x => x.OutstandingBalance)
            .ThenBy(x => x.Id)
            .Take(5)
            .Select(x => new OutstandingCustomerDto(
                x.Id,
                x.ShopName,
                x.OutstandingBalance
            ))
            .ToListAsync(ct);

        // =====================================
        // Current Inventory Alerts
        // =====================================

        var inventoryAlerts = await products
            .Where(x => x.CurrentStock <= 5)
            .OrderBy(x => x.CurrentStock)
            .ThenBy(x => x.Name)
            .Take(10)
            .Select(x => new InventoryAlertDto(
                x.Id,
                x.Name,
                x.CurrentStock,
                x.Unit
            ))
            .ToListAsync(ct);

        // =====================================
        // Recent Transactions
        // =====================================

        var recentSales = await sales
            .OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id)
            .Take(8)
            .Select(x => new AnalyticsRecentTransactionDto(
                "Sale",
                x.InvoiceNumber,
                x.SaleDate,
                x.CreatedAt,
                x.Customer.ShopName,
                x.TotalAmount
            ))
            .ToListAsync(ct);

        var recentPurchases = await purchases
            .OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id)
            .Take(8)
            .Select(x => new AnalyticsRecentTransactionDto(
                "Purchase",
                x.PurchaseNumber,
                x.PurchaseDate,
                x.CreatedAt,
                x.Supplier.Name,
                x.TotalAmount
            ))
            .ToListAsync(ct);

        var recentCollections = await collections
            .OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id)
            .Take(8)
            .Select(x => new AnalyticsRecentTransactionDto(
                "Collection",
                x.ReceiptNumber,
                x.CollectionDate,
                x.CreatedAt,
                x.Customer.ShopName,
                x.CollectionAmount
            ))
            .ToListAsync(ct);

        var recentTransactions = recentSales
            .Concat(recentPurchases)
            .Concat(recentCollections)
            .OrderByDescending(x => x.CreatedAt)
            .Take(8)
            .ToList();

        var result = new DashboardAnalyticsDto(
            fromDate,
            toDate,
            metrics,
            dailyAnalytics,
            topProducts,
            categorySales,
            topSuppliers,
            outstandingCustomers,
            inventoryAlerts,
            recentTransactions
        );

        await transaction.CommitAsync(ct);

        return result;
    }
}