namespace DistributionERP.DTOs.Suppliers;

public sealed record SupplierResponseDto(
    int Id,
    string SupplierCode,
    string Name,
    string Mobile,
    string Address,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);