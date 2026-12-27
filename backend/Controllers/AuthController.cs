using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DistributionERP.Common;
using DistributionERP.DTOs.Auth;
using DistributionERP.Interfaces;
using System.Security.Claims;

namespace DistributionERP.Controllers;

[ApiController]
[Route("api/auth")]
[Authorize]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequestDto request,
        CancellationToken ct)
    {
        var result = await _authService.LoginAsync(request, ct);

        if (result is null)
        {
            return Unauthorized(
                ApiResponse<LoginResponseDto>.Fail(
                    "Invalid username or password"));
        }

        return Ok(
            ApiResponse<LoginResponseDto>.Ok(
                result, "Login successful"));
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser(
        CancellationToken ct)
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out int id))
            return Unauthorized();

        var user = await _authService.GetCurrentUserAsync(id, ct);

        if (user is null)
            return Unauthorized();

        return Ok(
            ApiResponse<UserResponseDto>.Ok(user));
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(
        CancellationToken ct)
    {
        await _authService.LogoutAsync(User, ct);

        return Ok(
            ApiResponse<bool>.Ok(
                true, "Logout successful"));
    }
}