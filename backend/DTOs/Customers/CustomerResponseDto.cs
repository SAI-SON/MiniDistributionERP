namespace DistributionERP.DTOs.Customers;

public sealed record CustomerResponseDto(
    int Id,
    string CustomerCode,
    string ShopName,
    string ContactPerson,
    string Mobile,
    string Address,
    decimal OutstandingBalance,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);