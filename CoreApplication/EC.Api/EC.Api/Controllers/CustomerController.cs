using EC.Application.Customer.Create;
using EC.Application.Customer.Get;
using EC.Application.Dto;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EC.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class CustomerController : ControllerBase
{
    private readonly IMediator _mediator;

    public CustomerController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CreateCustomer([FromBody] CreateCustomerDto createCustomerDto)
    {
        var cmd = new CreateCustomerCommand() { Customer = createCustomerDto };
        await _mediator.Send(cmd);
        return CreatedAtAction(nameof(GetCustomer), null);
    }

    [HttpGet]
    public async Task<IActionResult> GetCustomer()
    {
        var result = await _mediator.Send(new GetCustomerQuery() { });
        return Ok(result);
    }
}
