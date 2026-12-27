using Microsoft.EntityFrameworkCore;

using DistributionERP.Common;
using DistributionERP.Data;
using DistributionERP.DTOs.Products;
using DistributionERP.Exceptions;
using DistributionERP.Interfaces;
using DistributionERP.Models;

namespace DistributionERP.Services;

public class ProductService : IProductService
{
    private readonly AppDbContext _context;

    public ProductService(AppDbContext context)
    {
        _context = context;
    }

    private IQueryable<ProductResponseDto> Project(
        IQueryable<Product> query)
    {
        return query.Select(x => new ProductResponseDto(
            x.Id,
            x.ProductCode,
            x.Name,
            x.CategoryId,
            x.Category.Name,
            x.Unit,
            x.PurchaseRate,
            x.SellingRate,
            x.CurrentStock,
            x.IsActive,
            x.CreatedAt,
            x.UpdatedAt));
    }

    public async Task<PaginatedResult<ProductResponseDto>>
        GetAllAsync(
            string? search,
            int? categoryId,
            bool? isActive,
            int pageNumber,
            int pageSize,
            CancellationToken ct)
    {
        var query = _context.Products.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();

            query = query.Where(x =>
                x.Name.ToLower().Contains(term) ||
                x.ProductCode.ToLower().Contains(term));
        }

        if (categoryId.HasValue)
            query = query.Where(x =>
                x.CategoryId == categoryId.Value);

        if (isActive.HasValue)
            query = query.Where(x =>
                x.IsActive == isActive.Value);

        return await ServiceSupport.PaginateAsync(
            Project(query.OrderBy(x => x.Name)
                         .ThenBy(x => x.Id)),
            pageNumber, pageSize, ct);
    }

    public async Task<ProductResponseDto?> GetByIdAsync(
        int id, CancellationToken ct)
    {
        return await Project(
            _context.Products.AsNoTracking()
                .Where(x => x.Id == id))
            .FirstOrDefaultAsync(ct);
    }

    private async Task ApplyProductDataAsync(
        Product product,
        CreateProductDto request,
        CancellationToken ct)
    {
        var code = ServiceSupport.RequiredText(
            request.ProductCode, "Product code", 30)
            .ToUpperInvariant();

        if (await _context.Products.AnyAsync(
            x => x.Id != product.Id &&
                 x.ProductCode.ToUpper() == code, ct))
        {
            throw new ConflictException(
                "Product code already exists.");
        }

        var categoryExists = await _context.Categories.AnyAsync(
            x => x.Id == request.CategoryId &&
                 (x.IsActive || x.Id == product.CategoryId), ct);

        if (!categoryExists)
            throw new BusinessRuleException(
                "Select a valid active category.");

        product.ProductCode = code;

        product.Name = ServiceSupport.RequiredText(
            request.Name, "Product name", 100);

        product.CategoryId = request.CategoryId;

        product.Unit = ServiceSupport.RequiredText(
            request.Unit, "Unit", 30);

        product.PurchaseRate = ServiceSupport.ValidateMoney(
            request.PurchaseRate, "Purchase rate");

        product.SellingRate = ServiceSupport.ValidateMoney(
            request.SellingRate, "Selling rate");
    }

    public async Task<ProductResponseDto> CreateAsync(
        CreateProductDto request,
        CancellationToken ct)
    {
        var product = new Product
        {
            CurrentStock = 0,
            IsActive = true
        };

        await ApplyProductDataAsync(product, request, ct);

        _context.Products.Add(product);

        await _context.SaveChangesAsync(ct);

        return (await GetByIdAsync(product.Id, ct))!;
    }

    public async Task<ProductResponseDto> UpdateAsync(
        int id,
        UpdateProductDto request,
        CancellationToken ct)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new NotFoundException(
                "Product not found.");

        await ApplyProductDataAsync(product, request, ct);

        product.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);

        return (await GetByIdAsync(id, ct))!;
    }

    public async Task ChangeStatusAsync(
        int id, bool isActive, CancellationToken ct)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new NotFoundException(
                "Product not found.");

        product.IsActive = isActive;
        product.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
    }
}
