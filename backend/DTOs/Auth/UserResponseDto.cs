namespace DistributionERP.DTOs.Auth;

public sealed record UserResponseDto(
    int Id,
    string Username,
    string FullName,
    bool IsActive
);