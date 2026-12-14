using Polly;
using ResilientCustomerApiDotnet9.Exceptions;
using ResilientCustomerApiDotnet9.Models;
using ResilientCustomerApiDotnet9.Options;
using ResilientCustomerApiDotnet9.Services;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Http.Resilience;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services
    .AddOptions<CustomerApiOptions>()
    .BindConfiguration(CustomerApiOptions.SectionName)
    .ValidateDataAnnotations()
    .Validate(
        options => Uri.TryCreate(
            options.BaseUrl,
            UriKind.Absolute,
            out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp ||
                uri.Scheme == Uri.UriSchemeHttps),
        "BaseUrl must be a valid HTTP or HTTPS URL.")
    .Validate(
        options => options.TotalTimeoutSeconds
            > options.AttemptTimeoutSeconds,
        "Total timeout must be greater than attempt timeout.")
    .Validate(
        options => options.SamplingDurationSeconds
            >= 2L * options.AttemptTimeoutSeconds,
        "Sampling duration must be at least twice the attempt timeout.")
    .ValidateOnStart();

builder.Services
    .AddHttpClient<CustomerService>((serviceProvider, client) =>
    {
        var config = serviceProvider
            .GetRequiredService<IOptions<CustomerApiOptions>>()
            .Value;

        client.BaseAddress = new Uri(config.BaseUrl);

        client.Timeout = Timeout.InfiniteTimeSpan;
    })
    .AddStandardResilienceHandler()
    .Configure((options, serviceProvider) =>
    {
        var config = serviceProvider
            .GetRequiredService<IOptions<CustomerApiOptions>>()
            .Value;

        // Total Timeout
        options.TotalRequestTimeout.Timeout =
            TimeSpan.FromSeconds(
                config.TotalTimeoutSeconds);

        // Attempt Timeout
        options.AttemptTimeout.Timeout =
            TimeSpan.FromSeconds(
                config.AttemptTimeoutSeconds);

        // Retry
        options.Retry.MaxRetryAttempts =
            config.MaxRetryAttempts;

        options.Retry.Delay =
            TimeSpan.FromMilliseconds(
                config.RetryDelayMilliseconds);

        options.Retry.BackoffType =
            DelayBackoffType.Exponential;

        options.Retry.UseJitter = true;

        // Circuit Breaker
        options.CircuitBreaker.FailureRatio =
            config.FailureRatio;

        options.CircuitBreaker.MinimumThroughput =
            config.MinimumThroughput;

        options.CircuitBreaker.SamplingDuration =
            TimeSpan.FromSeconds(
                config.SamplingDurationSeconds);

        options.CircuitBreaker.BreakDuration =
            TimeSpan.FromSeconds(
                config.BreakDurationSeconds);

        // Concurrency Limiting
        options.RateLimiter
            .DefaultRateLimiterOptions.PermitLimit =
                config.PermitLimit;

        options.RateLimiter
            .DefaultRateLimiterOptions.QueueLimit =
                config.QueueLimit;
    });


builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();

app.MapControllers();

// Simulate External Customer API

app.MapGet("/external/customers/{id:int}",
    async (int id, CancellationToken cancellationToken = default ) =>
    {
        switch (id)
        {
            case 2:
                await Task.Delay(TimeSpan.FromSeconds(15), cancellationToken);
                break;

            case 3:
                return Results.StatusCode(503);

            case 4:
                return Results.NotFound();

            case 5:
                return Results.Text(
                    "Invalid JSON",
                    "application/json");

            case 6:
                return Results.StatusCode(429);

            case 7:
                return Results.StatusCode(500);

            case 8:
                return Results.Ok(new Customer
                {
                    Id = 999,
                    Name = "Invalid Customer",
                    Email = "customer@example.com"
                });

            case 9:
                return Results.Ok(new Customer
                {
                    Id = id,
                    Name = "",
                    Email = "invalid-email"
                });

            case 10:
                return Results.Text(
                    "null",
                    "application/json");
        }

        return Results.Ok(new Customer
        {
            Id = id,
            Name = $"Customer {id}",
            Email = $"customer{id}@example.com"
        });
    });

app.Run();