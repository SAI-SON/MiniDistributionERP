using Microsoft.EntityFrameworkCore;
using DistributionERP.Common;
using DistributionERP.Data;
using DistributionERP.DTOs.Suppliers;
using DistributionERP.Exceptions;
using DistributionERP.Interfaces;
using DistributionERP.Models;

namespace DistributionERP.Services;

public class SupplierService : ISupplierService
{
    private readonly AppDbContext _context;

    public SupplierService(AppDbContext context)
    {
        _context = context;
    }

    private static IQueryable<SupplierResponseDto> Project(
        IQueryable<Supplier> query)
    {
        return query.Select(x => new SupplierResponseDto(
            x.Id,
            x.SupplierCode,
            x.Name,
            x.Mobile,
            x.Address,
            x.IsActive,
            x.CreatedAt,
            x.UpdatedAt));
    }

    public async Task<PaginatedResult<SupplierResponseDto>>
        GetAllAsync(
            string? search,
            bool? isActive,
            int pageNumber,
            int pageSize,
            CancellationToken ct)
    {
        var query = _context.Suppliers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();

            query = query.Where(x =>
                x.Name.ToLower().Contains(term) ||
                x.SupplierCode.ToLower().Contains(term) ||
                x.Mobile.Contains(term));
        }

        if (isActive.HasValue)
            query = query.Where(x =>
                x.IsActive == isActive.Value);

        return await ServiceSupport.PaginateAsync(
            Project(query.OrderBy(x => x.Name)
                         .ThenBy(x => x.Id)),
            pageNumber, pageSize, ct);
    }

    public async Task<SupplierResponseDto?> GetByIdAsync(
        int id, CancellationToken ct)
    {
        return await Project(
            _context.Suppliers.AsNoTracking()
                .Where(x => x.Id == id))
            .FirstOrDefaultAsync(ct);
    }

    private async Task ApplyDataAsync(
        Supplier supplier,
        CreateSupplierDto request,
        CancellationToken ct)
    {
        var code = ServiceSupport.RequiredText(
            request.SupplierCode, "Supplier code", 30)
            .ToUpperInvariant();

        if (await _context.Suppliers.AnyAsync(
            x => x.Id != supplier.Id &&
                 x.SupplierCode.ToUpper() == code, ct))
        {
            throw new ConflictException(
                "Supplier code already exists.");
        }

        supplier.SupplierCode = code;

        supplier.Name = ServiceSupport.RequiredText(
            request.Name, "Supplier name", 150);

        supplier.Mobile = ServiceSupport.RequiredText(
            request.Mobile, "Mobile", 20);

        supplier.Address = ServiceSupport.RequiredText(
            request.Address, "Address", 300);
    }

    public async Task<SupplierResponseDto> CreateAsync(
        CreateSupplierDto request,
        CancellationToken ct)
    {
        var supplier = new Supplier { IsActive = true };

        await ApplyDataAsync(supplier, request, ct);

        _context.Suppliers.Add(supplier);

        await _context.SaveChangesAsync(ct);

        return (await GetByIdAsync(supplier.Id, ct))!;
    }

    public async Task<SupplierResponseDto> UpdateAsync(
        int id,
        UpdateSupplierDto request,
        CancellationToken ct)
    {
        var supplier = await _context.Suppliers
            .FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new NotFoundException(
                "Supplier not found.");

        await ApplyDataAsync(supplier, request, ct);

        supplier.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);

        return (await GetByIdAsync(id, ct))!;
    }

    public async Task ChangeStatusAsync(
        int id, bool isActive, CancellationToken ct)
    {
        var supplier = await _context.Suppliers
            .FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new NotFoundException(
                "Supplier not found.");

        supplier.IsActive = isActive;
        supplier.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
    }
}
