using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

using DistributionERP.Data;
using DistributionERP.Models;
using DistributionERP.DTOs.Auth;
using DistributionERP.Interfaces;
using DistributionERP.Helpers;

namespace DistributionERP.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly JwtTokenHelper _jwtTokenHelper;
    private readonly IPasswordHasher<User> _passwordHasher;

    public AuthService(
        AppDbContext context,
        JwtTokenHelper jwtTokenHelper,
        IPasswordHasher<User> passwordHasher)
    {
        _context = context;
        _jwtTokenHelper = jwtTokenHelper;
        _passwordHasher = passwordHasher;
    }

    public async Task<LoginResponseDto?> LoginAsync(
        LoginRequestDto request,
        CancellationToken ct)
    {
        var username = request.Username.Trim().ToLowerInvariant();

        var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Username.ToLower() == username
                     && x.IsActive, ct);

        if (user is null)
            return null;

        var result = _passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            request.Password);

        if (result == PasswordVerificationResult.Failed)
            return null;

        var token = _jwtTokenHelper.GenerateToken(user);

        return new LoginResponseDto(
            token.Token,
            token.ExpiresAt,
            new UserResponseDto(
                user.Id,
                user.Username,
                user.FullName,
                user.IsActive));
    }

    public async Task<UserResponseDto?> GetCurrentUserAsync(
        int userId,
        CancellationToken ct)
    {
        return await _context.Users
            .AsNoTracking()
            .Where(x => x.Id == userId && x.IsActive)
            .Select(x => new UserResponseDto(
                x.Id,
                x.Username,
                x.FullName,
                x.IsActive))
            .FirstOrDefaultAsync(ct);
    }

    public async Task LogoutAsync(
        ClaimsPrincipal user,
        CancellationToken ct)
    {
        if (!int.TryParse(
            user.FindFirstValue(ClaimTypes.NameIdentifier),
            out int userId))
        {
            throw new UnauthorizedAccessException(
                "Invalid user session.");
        }

        if (!int.TryParse(
            user.FindFirstValue("token_version"),
            out int version))
        {
            throw new UnauthorizedAccessException(
                "Invalid token version.");
        }

        await _context.Users
            .Where(x => x.Id == userId
                        && x.TokenVersion == version)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(
                    x => x.TokenVersion,
                    x => x.TokenVersion + 1)
                .SetProperty(
                    x => x.UpdatedAt,
                    x => DateTime.UtcNow), ct);
    }
}
