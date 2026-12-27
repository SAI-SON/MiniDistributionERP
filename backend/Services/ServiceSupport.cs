using Microsoft.EntityFrameworkCore;
using DistributionERP.Common;
using DistributionERP.Exceptions;

namespace DistributionERP.Services;

internal static class ServiceSupport
{
    public const decimal MaxAmount = 9999999999999999.99m;

    public static string RequiredText(
        string? value, string field, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new BusinessRuleException(
                $"{field} is required.");

        value = value.Trim();

        if (value.Length > maxLength)
            throw new BusinessRuleException(
                $"{field} cannot exceed {maxLength} characters.");

        return value;
    }

    public static decimal ValidateMoney(
        decimal? value,
        string field,
        bool allowZero = true)
    {
        if (!value.HasValue ||
            value.Value < 0 ||
            value.Value > MaxAmount ||
            decimal.Round(value.Value, 2) != value.Value ||
            (!allowZero && value.Value == 0))
        {
            throw new BusinessRuleException(
                $"{field} is invalid.");
        }

        return value.Value;
    }

    // India business date (IST).
    public static DateOnly Today()
    {
        return DateOnly.FromDateTime(
            DateTime.UtcNow.AddMinutes(330));
    }

    public static DateOnly ValidateDate(DateOnly? date)
    {
        if (!date.HasValue ||
            date.Value < new DateOnly(1900, 1, 1) ||
            date.Value > Today())
        {
            throw new BusinessRuleException(
                "Invalid transaction date.");
        }

        return date.Value;
    }

    public static async Task<PaginatedResult<T>> PaginateAsync<T>(
        IQueryable<T> query,
        int pageNumber,
        int pageSize,
        CancellationToken ct)
    {
        if (pageNumber < 1 || pageSize < 1 || pageSize > 100)
            throw new BusinessRuleException(
                "Invalid pagination values.");

        int totalCount = await query.CountAsync(ct);

        long skip = (long)(pageNumber - 1) * pageSize;

        var items = skip >= totalCount
            ? new List<T>()
            : await query
                .Skip((int)skip)
                .Take(pageSize)
                .ToListAsync(ct);

        return new PaginatedResult<T>(
            items,
            totalCount,
            pageNumber,
            pageSize);
    }
}
