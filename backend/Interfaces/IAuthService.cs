using System.Security.Claims;
using DistributionERP.DTOs.Auth;

namespace DistributionERP.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(
        LoginRequestDto request,
        CancellationToken ct);

    Task<UserResponseDto?> GetCurrentUserAsync(
        int userId,
        CancellationToken ct);

    Task LogoutAsync(
        ClaimsPrincipal user,
        CancellationToken ct);
}
