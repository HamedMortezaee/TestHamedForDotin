using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Text.Json;
using ResilientCustomerApiDotnet9.Exceptions;
using ResilientCustomerApiDotnet9.Models;
using System.Diagnostics;

namespace ResilientCustomerApiDotnet9.Services;

public class CustomerService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<CustomerService> _logger;

    public CustomerService(HttpClient httpClient, ILogger<CustomerService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<Customer?> GetCustomerAsync(int id, CancellationToken cancellation = default)
    {
        var stopwatch = Stopwatch.StartNew();

        _logger.LogDebug(
            "Sending request to external customer service.");

        using var response = await _httpClient.GetAsync($"external/customers/{id}", cancellation);

        _logger.LogDebug(
            "External service responded. StatusCode: {StatusCode}, ElapsedMs: {ElapsedMs}",
            (int)response.StatusCode,
            stopwatch.ElapsedMilliseconds);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            _logger.LogDebug(
                "Customer not found in external service.");

            return null;
        }

        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync(cancellation);

        var customer = JsonSerializer.Deserialize<Customer>(
            content,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        if (customer is null)
        {
            throw new InvalidExternalResponseException(
                "Customer response is null.");
        }

        if (customer.Id != id)
        {
            throw new InvalidExternalResponseException(
                "Customer ID does not match the requested ID.");
        }

        if (string.IsNullOrWhiteSpace(customer.Name))
        {
            throw new InvalidExternalResponseException(
                "Customer name is invalid.");
        }

        if (string.IsNullOrWhiteSpace(customer.Email) ||
            !new EmailAddressAttribute().IsValid(customer.Email))
        {
            throw new InvalidExternalResponseException(
                "Customer email is invalid.");
        }

        _logger.LogDebug(
                "Customer retrieved successfully. ElapsedMs: {ElapsedMs}",
                stopwatch.ElapsedMilliseconds);

        return customer;
    }
}