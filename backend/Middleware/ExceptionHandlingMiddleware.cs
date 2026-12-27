using System.Text.Json;
using DistributionERP.Common;
using DistributionERP.Exceptions;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace DistributionERP.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;

    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (OperationCanceledException)
            when (context.RequestAborted.IsCancellationRequested)
        {
            // Client cancelled the request.
        }
        catch (Exception exception)
        {
            if (context.Response.HasStarted)
                throw;

            await HandleExceptionAsync(context, exception);
        }
    }

    private async Task HandleExceptionAsync(
        HttpContext context,
        Exception exception)
    {
        var (statusCode, message) = exception switch
        {
            InsufficientStockException ex =>
                (StatusCodes.Status409Conflict, ex.Message),

            InvalidCollectionException ex =>
                (StatusCodes.Status409Conflict, ex.Message),

            BusinessRuleException ex =>
                (StatusCodes.Status400BadRequest, ex.Message),

            NotFoundException ex =>
                (StatusCodes.Status404NotFound, ex.Message),

            ConflictException ex =>
                (StatusCodes.Status409Conflict, ex.Message),

            UnauthorizedAccessException =>
                (StatusCodes.Status401Unauthorized,
                    "Unauthorized access."),

            DbUpdateConcurrencyException =>
                (StatusCodes.Status409Conflict,
                    "Data was modified. Please try again."),

            DbUpdateException or PostgresException =>
                HandleDatabaseException(exception),

            _ =>
                (StatusCodes.Status500InternalServerError,
                    "An unexpected error occurred.")
        };

        if (statusCode >= 500)
        {
            _logger.LogError(
                exception,
                "Request failed. TraceId: {TraceId}",
                context.TraceIdentifier);
        }
        else
        {
            _logger.LogWarning(
                "Request failed with status {StatusCode}. TraceId: {TraceId}",
                statusCode,
                context.TraceIdentifier);
        }

        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var response = ApiResponse<object>.Fail(message);

        var json = JsonSerializer.Serialize(
            response,
            new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

        await context.Response.WriteAsync(
            json,
            context.RequestAborted);
    }

    private static (int StatusCode, string Message)
        HandleDatabaseException(Exception exception)
    {
        var postgresException =
            exception as PostgresException ??
            exception.InnerException as PostgresException;

        return postgresException?.SqlState switch
        {
            // Unique constraint violation
            "23505" =>
                (409, "A duplicate record exists. If retrying a transaction, use the same idempotency key."),

            // Foreign key violation
            "23503" =>
                (409, "The record is linked to another record or the referenced record does not exist."),

            // Check constraint violation
            "23514" =>
                (400, "The provided data violates a business constraint."),

            // Numeric value out of range
            "22003" =>
                (400, "The provided numeric value is out of range."),

            // Serialization failure or deadlock
            "40001" or "40P01" =>
                (409, "Transaction conflict. Please retry using the same idempotency key."),

            _ =>
                (500, "A database error occurred.")
        };
    }
}
