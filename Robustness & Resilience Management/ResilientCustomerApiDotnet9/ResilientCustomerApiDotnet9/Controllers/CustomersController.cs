using Microsoft.AspNetCore.Mvc;
using ResilientCustomerApiDotnet9.Services;
using System.ComponentModel.DataAnnotations;

namespace ResilientCustomerApiDotnet9.Controllers;

[ApiController]
[Route("api/customers")]
public class CustomersController : ControllerBase
{
    private readonly CustomerService _customerService;

    public CustomersController(CustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCustomer([Range(1, int.MaxValue)] int id,CancellationToken cancellation = default)
    {
        var customer = await _customerService
            .GetCustomerAsync(id, cancellation);

        if (customer is null)
        {
            return NotFound();
        }

        return Ok(customer);
    }
}