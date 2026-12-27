namespace DistributionERP.DTOs.Auth;

public sealed record LoginResponseDto(
    string Token,
    DateTime ExpiresAt,
    UserResponseDto User
);