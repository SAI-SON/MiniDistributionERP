using System.Security.Claims;
using System.Text;
using DistributionERP.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace DistributionERP.Extensions;

public static class AuthenticationExtensions
{
    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var key = configuration["Jwt:Key"]
            ?? throw new InvalidOperationException(
                "JWT key is not configured.");

        var issuer = configuration["Jwt:Issuer"]
            ?? throw new InvalidOperationException(
                "JWT issuer is not configured.");

        var audience = configuration["Jwt:Audience"]
            ?? throw new InvalidOperationException(
                "JWT audience is not configured.");

        if (Encoding.UTF8.GetByteCount(key) < 32)
        {
            throw new InvalidOperationException(
                "JWT key must contain at least 32 bytes.");
        }

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme =
                JwtBearerDefaults.AuthenticationScheme;

            options.DefaultChallengeScheme =
                JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.MapInboundClaims = false;
            options.IncludeErrorDetails = false;

            options.TokenValidationParameters =
                new TokenValidationParameters
                {
                    ValidateIssuer = true,

                    ValidateAudience = true,

                    ValidateLifetime = true,

                    ValidateIssuerSigningKey = true,

                    RequireExpirationTime = true,

                    RequireSignedTokens = true,

                    ValidIssuer = issuer,

                    ValidAudience = audience,

                    IssuerSigningKey =
                        new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(key)),

                    ValidAlgorithms = new[]
                    {
                        SecurityAlgorithms.HmacSha256
                    },

                    NameClaimType = ClaimTypes.Name,

                    RoleClaimType = ClaimTypes.Role,

                    ClockSkew = TimeSpan.Zero
                };

            options.Events = new JwtBearerEvents
            {
                OnTokenValidated = async context =>
                {
                    var userIdValue = context.Principal?
                        .FindFirst(ClaimTypes.NameIdentifier)?
                        .Value;

                    var tokenVersionValue = context.Principal?
                        .FindFirst("token_version")?
                        .Value;

                    if (!int.TryParse(userIdValue, out var userId) ||
                        !int.TryParse(tokenVersionValue,
                            out var tokenVersion))
                    {
                        context.Fail("Invalid token.");
                        return;
                    }

                    var dbContext = context.HttpContext
                        .RequestServices
                        .GetRequiredService<AppDbContext>();

                    var isValidUser = await dbContext.Users
                        .AsNoTracking()
                        .AnyAsync(user =>
                            user.Id == userId &&
                            user.IsActive &&
                            user.TokenVersion == tokenVersion,
                            context.HttpContext.RequestAborted);

                    if (!isValidUser)
                    {
                        context.Fail(
                            "Token is invalid or revoked.");
                    }
                }
            };
        });

        services.AddAuthorization();

        return services;
    }
}
