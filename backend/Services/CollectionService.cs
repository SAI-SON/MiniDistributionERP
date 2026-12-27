using System.Data;
using Microsoft.EntityFrameworkCore;

using DistributionERP.Common;
using DistributionERP.Data;
using DistributionERP.DTOs.Collections;
using DistributionERP.DTOs.Reports;
using DistributionERP.Exceptions;
using DistributionERP.Interfaces;
using DistributionERP.Models;

namespace DistributionERP.Services;

public class CollectionService : ICollectionService
{
    private readonly AppDbContext _context;

    public CollectionService(AppDbContext context)
    {
        _context = context;
    }

    private static IQueryable<CollectionResponseDto> Project(
        IQueryable<Collection> query)
    {
        return query.Select(x => new CollectionResponseDto(
            x.Id,
            x.ReceiptNumber,
            x.CollectionDate,
            x.CustomerId,
            x.Customer.ShopName,
            x.CollectionAmount,
            x.OutstandingBefore,
            x.OutstandingAfter,
            x.PaymentMode,
            x.Remarks,
            x.CreatedByUser.FullName,
            x.CreatedAt));
    }

    public async Task<PaginatedResult<CollectionResponseDto>>
        GetAllAsync(
            ReportFilterDto filters,
            int pageNumber,
            int pageSize,
            CancellationToken ct)
    {
        var query = TransactionSupport.FilterCollections(
            _context.Collections.AsNoTracking(),
            filters);

        return await ServiceSupport.PaginateAsync(
            Project(query.OrderByDescending(x => x.Id)),
            pageNumber, pageSize, ct);
    }

    public async Task<CollectionResponseDto?> GetByIdAsync(
        int id, CancellationToken ct)
    {
        return await Project(
            _context.Collections.AsNoTracking()
                .Where(x => x.Id == id))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<CollectionResponseDto> CreateAsync(
        CreateCollectionDto request,
        int adminId,
        Guid requestId,
        CancellationToken ct)
    {
        var date = ServiceSupport.ValidateDate(
            request.CollectionDate);

        var amount = ServiceSupport.ValidateMoney(
            request.CollectionAmount,
            "Collection amount",
            allowZero: false);

        if (!request.PaymentMode.HasValue ||
            !Enum.IsDefined(request.PaymentMode.Value))
        {
            throw new BusinessRuleException(
                "Invalid payment mode.");
        }

        if (request.Remarks?.Length > 300)
            throw new BusinessRuleException(
                "Remarks cannot exceed 300 characters.");

        string? remarks = string.IsNullOrWhiteSpace(request.Remarks)
            ? null
            : request.Remarks.Trim();

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable, ct);

        await TransactionSupport.ValidateAdminAsync(
            _context, adminId, requestId, ct);

        var existing = await _context.Collections
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.RequestId == requestId, ct);

        if (existing is not null)
        {
            bool same =
                existing.CreatedBy == adminId &&
                existing.CustomerId == request.CustomerId &&
                existing.CollectionDate == date &&
                existing.CollectionAmount == amount &&
                existing.PaymentMode == request.PaymentMode.Value &&
                existing.Remarks == remarks;

            if (!same)
                throw new ConflictException(
                    "Request ID was already used for another collection.");

            var result = (await GetByIdAsync(existing.Id, ct))!;

            await transaction.CommitAsync(ct);

            return result;
        }

        // Inactive customers can still pay previous dues.
        var customer = await _context.Customers
            .FirstOrDefaultAsync(
                x => x.Id == request.CustomerId, ct)
            ?? throw new NotFoundException(
                "Customer not found.");

        if (amount > customer.OutstandingBalance)
        {
            throw new InvalidCollectionException(
                "Collection amount exceeds outstanding balance.");
        }

        decimal before = customer.OutstandingBalance;

        customer.OutstandingBalance -= amount;
        customer.UpdatedAt = DateTime.UtcNow;

        var collection = new Collection
        {
            ReceiptNumber =
                TransactionSupport.TemporaryNumber("REC", requestId),
            CollectionDate = date,
            CustomerId = customer.Id,
            CollectionAmount = amount,
            OutstandingBefore = before,
            OutstandingAfter = customer.OutstandingBalance,
            PaymentMode = request.PaymentMode.Value,
            Remarks = remarks,
            CreatedBy = adminId,
            RequestId = requestId
        };

        _context.Collections.Add(collection);

        await _context.SaveChangesAsync(ct);

        collection.ReceiptNumber =
            TransactionSupport.FinalNumber(
                "REC", collection.Id);

        await _context.SaveChangesAsync(ct);

        await transaction.CommitAsync(ct);

        return (await GetByIdAsync(collection.Id, ct))!;
    }
}
