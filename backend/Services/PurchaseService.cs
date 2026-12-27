using System.Data;
using Microsoft.EntityFrameworkCore;

using DistributionERP.Common;
using DistributionERP.Data;
using DistributionERP.DTOs.Purchases;
using DistributionERP.DTOs.Reports;
using DistributionERP.Enums;
using DistributionERP.Exceptions;
using DistributionERP.Interfaces;
using DistributionERP.Models;

namespace DistributionERP.Services;

public class PurchaseService : IPurchaseService
{
    private readonly AppDbContext _context;

    public PurchaseService(AppDbContext context)
    {
        _context = context;
    }

    private static IQueryable<PurchaseResponseDto> Project(
        IQueryable<PurchaseHeader> query)
    {
        return query.Select(x => new PurchaseResponseDto(
            x.Id,
            x.PurchaseNumber,
            x.PurchaseDate,
            x.SupplierId,
            x.Supplier.Name,
            x.SupplierInvoiceReference,
            x.TotalAmount,
            x.CreatedByUser.FullName,
            x.CreatedAt,
            x.PurchaseLines.OrderBy(l => l.Id)
                .Select(l => new PurchaseLineResponseDto(
                    l.Id,
                    l.ProductId,
                    l.Product.ProductCode,
                    l.Product.Name,
                    l.Product.Unit,
                    l.Quantity,
                    l.PurchaseRate,
                    l.LineAmount))
                .ToList()));
    }

    public async Task<PaginatedResult<PurchaseResponseDto>>
        GetAllAsync(
            ReportFilterDto filters,
            int pageNumber,
            int pageSize,
            CancellationToken ct)
    {
        var query = TransactionSupport.FilterPurchases(
            _context.PurchaseHeaders.AsNoTracking(),
            filters);

        return await ServiceSupport.PaginateAsync(
            Project(query.OrderByDescending(x => x.Id)),
            pageNumber, pageSize, ct);
    }

    public async Task<PurchaseResponseDto?> GetByIdAsync(
        int id, CancellationToken ct)
    {
        return await Project(
            _context.PurchaseHeaders.AsNoTracking()
                .Where(x => x.Id == id))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<PurchaseResponseDto> CreateAsync(
        CreatePurchaseDto request,
        int adminId,
        Guid requestId,
        CancellationToken ct)
    {
        var date = ServiceSupport.ValidateDate(
            request.PurchaseDate);

        var reference = ServiceSupport.RequiredText(
            request.SupplierInvoiceReference,
            "Supplier invoice reference", 100);

        if (request.PurchaseLines is null ||
            request.PurchaseLines.Count == 0)
            throw new BusinessRuleException(
                "At least one purchase line is required.");

        var lines = request.PurchaseLines.Select(l => (
            l.ProductId,
            l.Quantity,
            Rate: ServiceSupport.ValidateMoney(
                l.PurchaseRate, "Purchase rate")
        )).ToList();

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable, ct);

        await TransactionSupport.ValidateAdminAsync(
            _context, adminId, requestId, ct);

        // Duplicate request handling.
        var existing = await _context.PurchaseHeaders
            .AsNoTracking()
            .Include(x => x.PurchaseLines)
            .FirstOrDefaultAsync(
                x => x.RequestId == requestId, ct);

        if (existing is not null)
        {
            bool same =
                existing.CreatedBy == adminId &&
                existing.SupplierId == request.SupplierId &&
                existing.PurchaseDate == date &&
                existing.SupplierInvoiceReference == reference &&
                TransactionSupport.SameLines(
                    existing.PurchaseLines.Select(l =>
                        (l.ProductId, l.Quantity, l.PurchaseRate)),
                    lines);

            if (!same)
                throw new ConflictException(
                    "Request ID was already used for another purchase.");

            var result = (await GetByIdAsync(existing.Id, ct))!;

            await transaction.CommitAsync(ct);

            return result;
        }

        bool supplierExists = await _context.Suppliers.AnyAsync(
            x => x.Id == request.SupplierId && x.IsActive,
            ct);

        if (!supplierExists)
            throw new BusinessRuleException(
                "Select an active supplier.");

        var purchase = new PurchaseHeader
        {
            PurchaseNumber =
                TransactionSupport.TemporaryNumber("PUR", requestId),
            PurchaseDate = date,
            SupplierId = request.SupplierId,
            SupplierInvoiceReference = reference,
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
                item.Quantity, item.Rate);

            if (product.CurrentStock >
                int.MaxValue - item.Quantity)
            {
                throw new BusinessRuleException(
                    "Stock quantity exceeds allowed range.");
            }

            int stockBefore = product.CurrentStock;

            product.CurrentStock += item.Quantity;
            product.UpdatedAt = DateTime.UtcNow;

            var line = new PurchaseLine
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                PurchaseRate = item.Rate,
                LineAmount = amount
            };

            line.StockMovement = new StockMovement
            {
                ProductId = product.Id,
                MovementType = StockMovementType.In,
                Quantity = item.Quantity,
                StockBefore = stockBefore,
                StockAfter = product.CurrentStock,
                MovementDate = date
            };

            purchase.PurchaseLines.Add(line);

            total = ServiceSupport.ValidateMoney(
                total + amount, "Purchase total");
        }

        purchase.TotalAmount = total;

        _context.PurchaseHeaders.Add(purchase);

        await _context.SaveChangesAsync(ct);

        purchase.PurchaseNumber =
            TransactionSupport.FinalNumber(
                "PUR", purchase.Id);

        await _context.SaveChangesAsync(ct);

        await transaction.CommitAsync(ct);

        return (await GetByIdAsync(purchase.Id, ct))!;
    }
}
