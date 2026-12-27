using Microsoft.EntityFrameworkCore;

using DistributionERP.Common;
using DistributionERP.Data;
using DistributionERP.DTOs.Categories;
using DistributionERP.Exceptions;
using DistributionERP.Interfaces;
using DistributionERP.Models;

namespace DistributionERP.Services;

public class CategoryService : ICategoryService
{
    private readonly AppDbContext _context;

    public CategoryService(AppDbContext context)
    {
        _context = context;
    }

    private IQueryable<CategoryResponseDto> Project(
        IQueryable<Category> query)
    {
        return query.Select(x => new CategoryResponseDto(
            x.Id,
            x.Name,
            x.IsActive,
            x.Products.Count(),
            x.CreatedAt,
            x.UpdatedAt));
    }

    public async Task<PaginatedResult<CategoryResponseDto>>
        GetAllAsync(
            string? search,
            bool? isActive,
            int pageNumber,
            int pageSize,
            CancellationToken ct)
    {
        var query = _context.Categories.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();

            query = query.Where(x =>
                x.Name.ToLower().Contains(term));
        }

        if (isActive.HasValue)
            query = query.Where(x =>
                x.IsActive == isActive.Value);

        return await ServiceSupport.PaginateAsync(
            Project(query.OrderBy(x => x.Name)
                         .ThenBy(x => x.Id)),
            pageNumber, pageSize, ct);
    }

    public async Task<CategoryResponseDto?> GetByIdAsync(
        int id, CancellationToken ct)
    {
        return await Project(
            _context.Categories.AsNoTracking()
                .Where(x => x.Id == id))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<CategoryResponseDto> CreateAsync(
        CreateCategoryDto request,
        CancellationToken ct)
    {
        var name = ServiceSupport.RequiredText(
            request.Name, "Category name", 100);

        var normalized = name.ToLowerInvariant();

        if (await _context.Categories.AnyAsync(
            x => x.Name.ToLower() == normalized, ct))
        {
            throw new ConflictException(
                "Category already exists.");
        }

        var category = new Category
        {
            Name = name,
            IsActive = true
        };

        _context.Categories.Add(category);

        await _context.SaveChangesAsync(ct);

        return (await GetByIdAsync(category.Id, ct))!;
    }

    public async Task<CategoryResponseDto> UpdateAsync(
        int id,
        UpdateCategoryDto request,
        CancellationToken ct)
    {
        var category = await _context.Categories
            .FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new NotFoundException(
                "Category not found.");

        var name = ServiceSupport.RequiredText(
            request.Name, "Category name", 100);

        var normalized = name.ToLowerInvariant();

        if (await _context.Categories.AnyAsync(
            x => x.Id != id &&
                 x.Name.ToLower() == normalized, ct))
        {
            throw new ConflictException(
                "Category name already exists.");
        }

        category.Name = name;
        category.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);

        return (await GetByIdAsync(id, ct))!;
    }

    public async Task ChangeStatusAsync(
        int id,
        bool isActive,
        CancellationToken ct)
    {
        var category = await _context.Categories
            .FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new NotFoundException(
                "Category not found.");

        category.IsActive = isActive;
        category.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
    }
}
