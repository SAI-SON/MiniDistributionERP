using System.Data;
using Microsoft.EntityFrameworkCore;

using DistributionERP.Common;
using DistributionERP.Data;
using DistributionERP.DTOs.Sales;
using DistributionERP.DTOs.Reports;
using DistributionERP.Enums;
using DistributionERP.Exceptions;
using DistributionERP.Interfaces;
using DistributionERP.Models;

namespace DistributionERP.Services;

public class SalesService : ISalesService
{
    private readonly AppDbContext _context;

    public SalesService(AppDbContext context)
    {
        _context = context;
    }

    private static IQueryable<SalesResponseDto> Project(
        IQueryable<SalesHeader> query)
    {
        return query.Select(x => new SalesResponseDto(
            x.Id,
            x.InvoiceNumber,
            x.SaleDate,
            x.CustomerId,
            x.Customer.ShopName,
            x.PaymentType,
            x.TotalAmount,
            x.CreatedByUser.FullName,
            x.CreatedAt,
            x.SalesLines.OrderBy(l => l.Id)
                .Select(l => new SalesLineResponseDto(
                    l.Id,
                    l.ProductId,
                    l.Product.ProductCode,
                    l.Product.Name,
                    l.Product.Unit,
                    l.Quantity,
                    l.SellingRate,
                    l.LineAmount))
                .ToList()));
    }

    public async Task<PaginatedResult<SalesResponseDto>>
        GetAllAsync(
            ReportFilterDto filters,
            int pageNumber,
            int pageSize,
            CancellationToken ct)
    {
        var query = TransactionSupport.FilterSales(
            _context.SalesHeaders.AsNoTracking(),
            filters);

        return await ServiceSupport.PaginateAsync(
            Project(query.OrderByDescending(x => x.Id)),
            pageNumber, pageSize, ct);
    }

    public async Task<SalesResponseDto?> GetByIdAsync(
        int id, CancellationToken ct)
    {
        return await Project(
            _context.SalesHeaders.AsNoTracking()
                .Where(x => x.Id == id))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<SalesResponseDto> CreateAsync(
        CreateSaleDto request,
        int adminId,
        Guid requestId,
        CancellationToken ct)
    {
        var date = ServiceSupport.ValidateDate(
            request.SaleDate);

        if (!request.PaymentType.HasValue ||
            !Enum.IsDefined(request.PaymentType.Value))
        {
            throw new BusinessRuleException(
                "Invalid payment type.");
        }

        var paymentType = request.PaymentType.Value;

        if (request.SalesLines is null ||
            request.SalesLines.Count == 0)
        {
            throw new BusinessRuleException(
                "At least one sales line is required.");
        }

        var lines = request.SalesLines.Select(l => (
            l.ProductId,
            l.Quantity,
            Rate: ServiceSupport.ValidateMoney(
                l.SellingRate, "Selling rate")
        )).ToList();

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable, ct);

        await TransactionSupport.ValidateAdminAsync(
            _context, adminId, requestId, ct);

        // Prevent duplicate sales.
        var existing = await _context.SalesHeaders
            .AsNoTracking()
            .Include(x => x.SalesLines)
            .FirstOrDefaultAsync(
                x => x.RequestId == requestId, ct);

        if (existing is not null)
        {
            bool same =
                existing.CreatedBy == adminId &&
                existing.CustomerId == request.CustomerId &&
                existing.SaleDate == date &&
                existing.PaymentType == paymentType &&
                TransactionSupport.SameLines(
                    existing.SalesLines.Select(l =>
                        (l.ProductId, l.Quantity, l.SellingRate)),
                    lines);

            if (!same)
                throw new ConflictException(
                    "Request ID was already used for another sale.");

            var result = (await GetByIdAsync(existing.Id, ct))!;

            await transaction.CommitAsync(ct);

            return result;
        }

        var customer = await _context.Customers
            .FirstOrDefaultAsync(
                x => x.Id == request.CustomerId
                     && x.IsActive, ct)
            ?? throw new NotFoundException(
                "Active customer not found.");

        var sale = new SalesHeader
        {
            InvoiceNumber =
                TransactionSupport.TemporaryNumber("INV", requestId),
            SaleDate = date,
            CustomerId = customer.Id,
            PaymentType = paymentType,
            RequestId = requestId,
            CreatedBy = adminId
        };

        decimal total = 0;

        foreach (var item in lines.OrderBy(x => x.ProductId))
        {
            var product = await _context.Products
                .Include(x => x.Category)
                .FirstOrDefaultAsync(
                    x => x.Id == item.ProductId
                         && x.IsActive
                         && x.Category.IsActive, ct)
                ?? throw new NotFoundException(
                    "Active product not found.");

            decimal amount = TransactionSupport.LineAmount(
                item.Quantity,
                item.Rate);

            // Validate available stock.
            if (item.Quantity > product.CurrentStock)
            {
                throw new InsufficientStockException(
                    $"Insufficient stock for {product.Name}. " +
                    $"Available: {product.CurrentStock}");
            }

            int stockBefore = product.CurrentStock;

            product.CurrentStock -= item.Quantity;
            product.UpdatedAt = DateTime.UtcNow;

            var line = new SalesLine
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                SellingRate = item.Rate,
                LineAmount = amount
            };

            line.StockMovement = new StockMovement
            {
                ProductId = product.Id,
                MovementType = StockMovementType.Out,
                Quantity = item.Quantity,
                StockBefore = stockBefore,
                StockAfter = product.CurrentStock,
                MovementDate = date
            };

            sale.SalesLines.Add(line);

            total = ServiceSupport.ValidateMoney(
                total + amount, "Sales total");
        }

        sale.TotalAmount = total;

        // Only credit sales increase outstanding.
        if (paymentType == PaymentType.Credit)
        {
            customer.OutstandingBalance =
                ServiceSupport.ValidateMoney(
                    customer.OutstandingBalance + total,
                    "Outstanding balance");

            customer.UpdatedAt = DateTime.UtcNow;
        }

        _context.SalesHeaders.Add(sale);

        await _context.SaveChangesAsync(ct);

        sale.InvoiceNumber =
            TransactionSupport.FinalNumber("INV", sale.Id);

        await _context.SaveChangesAsync(ct);

        await transaction.CommitAsync(ct);

        return (await GetByIdAsync(sale.Id, ct))!;
    }
}
