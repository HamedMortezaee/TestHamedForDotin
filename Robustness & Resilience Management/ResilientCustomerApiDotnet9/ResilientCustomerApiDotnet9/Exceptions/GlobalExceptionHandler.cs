using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Polly.CircuitBreaker;
using Polly.RateLimiting;
using Polly.Timeout;
using System.Text.Json;

namespace ResilientCustomerApiDotnet9.Exceptions;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (httpContext.RequestAborted.IsCancellationRequested)
        {
            return false;
        }

        var (statusCode, title) = exception switch
        {
            TimeoutRejectedException => (
                StatusCodes.Status504GatewayTimeout,
                "External service timeout"),

            BrokenCircuitException => (
                StatusCodes.Status503ServiceUnavailable,
                "External service unavailable"),

            RateLimiterRejectedException => (
                StatusCodes.Status503ServiceUnavailable,
                "Service capacity exceeded"),

            HttpRequestException => (
                StatusCodes.Status502BadGateway,
                "External service request failed"),

            JsonException or InvalidExternalResponseException => (
                StatusCodes.Status502BadGateway,
                "Invalid external service response"),

            _ => (
                StatusCodes.Status500InternalServerError,
                "Internal server error")
        };

        _logger.LogError(
            exception,
            "Request failed. Path: {Path}, StatusCode: {StatusCode}, TraceId: {TraceId}",
            httpContext.Request.Path,
            statusCode,
            httpContext.TraceIdentifier);

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Instance = httpContext.Request.Path.Value
        };

        problemDetails.Extensions["traceId"] =
            httpContext.TraceIdentifier;

        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(
            problemDetails,
            options: null,
            contentType: "application/problem+json",
            cancellationToken: cancellationToken);

        return true;
    }
}