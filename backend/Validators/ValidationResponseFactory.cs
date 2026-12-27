using DistributionERP.Common;
using Microsoft.AspNetCore.Mvc;

namespace DistributionERP.Validators;

public static class ValidationResponseFactory
{
    public static IActionResult Create(ActionContext context)
    {
        var errors = context.ModelState
            .Where(x => x.Value != null &&
                        x.Value.Errors.Count > 0)
            .SelectMany(x => x.Value!.Errors.Select(error =>
            {
                var message = string.IsNullOrWhiteSpace(
                    error.ErrorMessage)
                    ? "Invalid value."
                    : error.ErrorMessage;

                return $"{x.Key}: {message}";
            }))
            .Distinct()
            .ToArray();

        var response = ApiResponse<object>.Fail(
            "Request validation failed.",
            errors
        );

        return new BadRequestObjectResult(response);
    }
}
