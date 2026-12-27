using Microsoft.EntityFrameworkCore;
using DistributionERP.Common;
using DistributionERP.Data;
using DistributionERP.DTOs.Customers;
using DistributionERP.Exceptions;
using DistributionERP.Interfaces;
using DistributionERP.Models;

namespace DistributionERP.Services;

public class CustomerService : ICustomerService
{
    private readonly AppDbContext _context;

    public CustomerService(AppDbContext context)
    {
        _context = context;
    }

    private static IQueryable<CustomerResponseDto> Project(
        IQueryable<Customer> query)
    {
        return query.Select(x => new CustomerResponseDto(
            x.Id,
            x.CustomerCode,
            x.ShopName,
            x.ContactPerson,
            x.Mobile,
            x.Address,
            x.OutstandingBalance,
            x.IsActive,
            x.CreatedAt,
            x.UpdatedAt));
    }

    public async Task<PaginatedResult<CustomerResponseDto>>
        GetAllAsync(
            string? search,
            bool? isActive,
            int pageNumber,
            int pageSize,
            CancellationToken ct)
    {
        var query = _context.Customers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();

            query = query.Where(x =>
                x.ShopName.ToLower().Contains(term) ||
                x.CustomerCode.ToLower().Contains(term) ||
                x.Mobile.Contains(term));
        }

        if (isActive.HasValue)
            query = query.Where(x =>
                x.IsActive == isActive.Value);

        return await ServiceSupport.PaginateAsync(
            Project(query.OrderBy(x => x.ShopName)
                         .ThenBy(x => x.Id)),
            pageNumber, pageSize, ct);
    }

    public async Task<CustomerResponseDto?> GetByIdAsync(
        int id, CancellationToken ct)
    {
        return await Project(
            _context.Customers.AsNoTracking()
                .Where(x => x.Id == id))
            .FirstOrDefaultAsync(ct);
    }

    private async Task ApplyDataAsync(
        Customer customer,
        CreateCustomerDto request,
        CancellationToken ct)
    {
        var code = ServiceSupport.RequiredText(
            request.CustomerCode, "Customer code", 30)
            .ToUpperInvariant();

        if (await _context.Customers.AnyAsync(
            x => x.Id != customer.Id &&
                 x.CustomerCode.ToUpper() == code, ct))
        {
            throw new ConflictException(
                "Customer code already exists.");
        }

        customer.CustomerCode = code;

        customer.ShopName = ServiceSupport.RequiredText(
            request.ShopName, "Shop name", 150);

        customer.ContactPerson = ServiceSupport.RequiredText(
            request.ContactPerson, "Contact person", 100);

        customer.Mobile = ServiceSupport.RequiredText(
            request.Mobile, "Mobile", 20);

        customer.Address = ServiceSupport.RequiredText(
            request.Address, "Address", 300);
    }

    public async Task<CustomerResponseDto> CreateAsync(
        CreateCustomerDto request,
        CancellationToken ct)
    {
        var customer = new Customer
        {
            OutstandingBalance = 0,
            IsActive = true
        };

        await ApplyDataAsync(customer, request, ct);

        _context.Customers.Add(customer);

        await _context.SaveChangesAsync(ct);

        return (await GetByIdAsync(customer.Id, ct))!;
    }

    public async Task<CustomerResponseDto> UpdateAsync(
        int id,
        UpdateCustomerDto request,
        CancellationToken ct)
    {
        var customer = await _context.Customers
            .FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new NotFoundException(
                "Customer not found.");

        await ApplyDataAsync(customer, request, ct);

        customer.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);

        return (await GetByIdAsync(id, ct))!;
    }

    public async Task ChangeStatusAsync(
        int id, bool isActive, CancellationToken ct)
    {
        var customer = await _context.Customers
            .FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new NotFoundException(
                "Customer not found.");

        customer.IsActive = isActive;
        customer.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
    }
}
