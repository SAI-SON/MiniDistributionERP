namespace DistributionERP.DTOs.Categories;

public sealed record CategoryResponseDto(
    int Id,
    string Name,
    bool IsActive,
    int ProductCount,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);