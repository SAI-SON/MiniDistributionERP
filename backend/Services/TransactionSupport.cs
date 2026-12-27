using Microsoft.EntityFrameworkCore;
using DistributionERP.Data;
using DistributionERP.DTOs.Reports;
using DistributionERP.Exceptions;
using DistributionERP.Models;

namespace DistributionERP.Services;

internal static class TransactionSupport
{
    public static async Task ValidateAdminAsync(
        AppDbContext context,
        int adminId,
        Guid requestId,
        CancellationToken ct)
    {
        if (requestId == Guid.Empty)
            throw new BusinessRuleException(
                "A valid request ID is required.");

        if (!await context.Users.AnyAsync(
            x => x.Id == adminId && x.IsActive, ct))
        {
            throw new UnauthorizedAccessException(
                "Invalid administrator.");
        }
    }

    public static decimal LineAmount(
        int quantity, decimal rate)
    {
        if (quantity <= 0)
            throw new BusinessRuleException(
                "Quantity must be greater than zero.");

        return ServiceSupport.ValidateMoney(
            quantity * rate, "Line amount");
    }

    public static string TemporaryNumber(
        string prefix, Guid requestId)
    {
        return $"{prefix}-TMP-{requestId:N}";
    }

    public static string FinalNumber(
        string prefix, int id)
    {
        return $"{prefix}-{id:D6}";
    }

    public static IQueryable<PurchaseHeader> FilterPurchases(
        IQueryable<PurchaseHeader> query,
        ReportFilterDto filter)
    {
        if (filter.FromDate.HasValue)
            query = query.Where(x =>
                x.PurchaseDate >= filter.FromDate.Value);

        if (filter.ToDate.HasValue)
            query = query.Where(x =>
                x.PurchaseDate <= filter.ToDate.Value);

        if (filter.SupplierId.HasValue)
            query = query.Where(x =>
                x.SupplierId == filter.SupplierId.Value);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim().ToLowerInvariant();

            query = query.Where(x =>
                x.PurchaseNumber.ToLower().Contains(term) ||
                x.SupplierInvoiceReference.ToLower().Contains(term) ||
                x.Supplier.Name.ToLower().Contains(term));
        }

        return query;
    }

    public static IQueryable<SalesHeader> FilterSales(
        IQueryable<SalesHeader> query,
        ReportFilterDto filter)
    {
        if (filter.FromDate.HasValue)
            query = query.Where(x =>
                x.SaleDate >= filter.FromDate.Value);

        if (filter.ToDate.HasValue)
            query = query.Where(x =>
                x.SaleDate <= filter.ToDate.Value);

        if (filter.CustomerId.HasValue)
            query = query.Where(x =>
                x.CustomerId == filter.CustomerId.Value);

        if (filter.PaymentType.HasValue)
            query = query.Where(x =>
                x.PaymentType == filter.PaymentType.Value);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim().ToLowerInvariant();

            query = query.Where(x =>
                x.InvoiceNumber.ToLower().Contains(term) ||
                x.Customer.ShopName.ToLower().Contains(term));
        }

        return query;
    }

    public static IQueryable<Collection> FilterCollections(
        IQueryable<Collection> query,
        ReportFilterDto filter)
    {
        if (filter.FromDate.HasValue)
            query = query.Where(x =>
                x.CollectionDate >= filter.FromDate.Value);

        if (filter.ToDate.HasValue)
            query = query.Where(x =>
                x.CollectionDate <= filter.ToDate.Value);

        if (filter.CustomerId.HasValue)
            query = query.Where(x =>
                x.CustomerId == filter.CustomerId.Value);

        return query;
    }

    public static bool SameLines(
        IEnumerable<(int ProductId, int Quantity, decimal Rate)> first,
        IEnumerable<(int ProductId, int Quantity, decimal Rate)> second)
    {
        return first.OrderBy(x => x.ProductId)
            .ThenBy(x => x.Quantity)
            .ThenBy(x => x.Rate)
            .SequenceEqual(
                second.OrderBy(x => x.ProductId)
                    .ThenBy(x => x.Quantity)
                    .ThenBy(x => x.Rate));
    }
}
