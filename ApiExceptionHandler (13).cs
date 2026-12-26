using Contoso.Logistics.Shipments.Api.Domain;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Contoso.Logistics.Shipments.Api.Infrastructure;

/// <summary>Maps domain and infrastructure exceptions to RFC 7807 problem responses.</summary>
public sealed class ApiExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetails;
    private readonly ILogger<ApiExceptionHandler> _logger;

    public ApiExceptionHandler(IProblemDetailsService problemDetails, ILogger<ApiExceptionHandler> logger)
    {
        _problemDetails = problemDetails;
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        (int status, string title) = exception switch
        {
            NotFoundException => (StatusCodes.Status404NotFound, "Resource not found"),
            BusinessRuleException => (StatusCodes.Status409Conflict, "Business rule violated"),
            DbUpdateConcurrencyException => (StatusCodes.Status409Conflict, "The resource was changed by another request"),
            DependencyUnavailableException => (StatusCodes.Status503ServiceUnavailable, "A dependent module is unavailable"),
            _ => (0, string.Empty)
        };
        if (status == 0)
        {
            return false;   // unexpected: the default handler logs it and returns 500
        }

        _logger.LogInformation("Request {Path} failed with {Status}: {Message}", httpContext.Request.Path, status, exception.Message);
        httpContext.Response.StatusCode = status;
        return await _problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = exception is DbUpdateConcurrencyException ? "Reload the resource and try again." : exception.Message
            }
        });
    }
}

/// <summary>Another Contoso Logistics module could not be reached or failed (HTTP 503).</summary>
public sealed class DependencyUnavailableException : Exception
{
    public DependencyUnavailableException(string module, Exception innerException)
        : base($"The {module} module is not reachable.", innerException)
    {
    }

    public DependencyUnavailableException(string module, int statusCode)
        : base($"The {module} module returned HTTP {statusCode}.")
    {
    }
}
