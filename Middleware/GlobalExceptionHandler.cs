using Microsoft.AspNetCore.Diagnostics;
using System.Diagnostics;
using System.Net;
using System.Text.Json;

namespace SerilogNestingMiddlewarePOC.Middleware;

/// <summary>
/// Global exception handler that logs full exception details including Exception.Data
/// Only returns correlation ID to frontend for security
/// Uses Activity ID for distributed tracing with GUID fallback for guaranteed uniqueness
/// </summary>
public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        // Use Activity ID for distributed tracing, fallback to GUID for guaranteed uniqueness
        var correlationId = Activity.Current?.Id ?? Guid.NewGuid().ToString();

        // Add correlation ID to response headers for client access
        httpContext.Response.Headers.Append("X-Correlation-Id", correlationId);

        // Build structured exception data
        var exceptionDetails = new Dictionary<string, object>
        {
            ["Type"] = exception.GetType().FullName ?? "Unknown",
            ["Message"] = exception.Message,
            ["StackTrace"] = exception.StackTrace ?? "No stack trace",
            ["Source"] = exception.Source ?? "Unknown",
            ["CorrelationId"] = correlationId
        };

        // Capture Exception.Data dictionary
        if (exception.Data.Count > 0)
        {
            var dataDict = new Dictionary<string, object?>();
            foreach (var key in exception.Data.Keys)
            {
                dataDict[key.ToString() ?? "null"] = exception.Data[key];
            }
            exceptionDetails["ExceptionData"] = dataDict;
        }

        // Capture inner exceptions
        var innerExceptions = new List<object>();
        var currentException = exception.InnerException;
        var depth = 1;

        while (currentException != null)
        {
            innerExceptions.Add(new
            {
                Depth = depth,
                Type = currentException.GetType().FullName,
                Message = currentException.Message,
                StackTrace = currentException.StackTrace
            });
            currentException = currentException.InnerException;
            depth++;
        }

        if (innerExceptions.Any())
        {
            exceptionDetails["InnerExceptions"] = innerExceptions;
        }

        // Handle AggregateException specially
        if (exception is AggregateException aggregateEx)
        {
            var aggregatedExceptions = aggregateEx.InnerExceptions.Select((ex, index) => new
            {
                Index = index,
                Type = ex.GetType().FullName,
                Message = ex.Message,
                StackTrace = ex.StackTrace
            }).ToList();

            exceptionDetails["AggregateExceptions"] = aggregatedExceptions;
        }

        // Log with Serilog using structured logging
        _logger.LogError(exception,
            "Unhandled exception: {ExceptionType} | CorrelationId: {CorrelationId} | Path: {Path} | Exception.Data: {@ExceptionData}",
            exception.GetType().FullName,
            correlationId,
            httpContext.Request.Path,
            exceptionDetails.ContainsKey("ExceptionData") ? exceptionDetails["ExceptionData"] : null);

        // Return minimal error response (secure for all environments)
        httpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
        httpContext.Response.ContentType = "application/json";

        var response = new
        {
            Error = "Internal Server Error",
            CorrelationId = correlationId,
            Message = "An unexpected error occurred. Please contact support with the correlation ID if the issue persists."
        };

        await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

        return true; // Exception handled
    }
}
