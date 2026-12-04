using EC.Application.Case.Create;
using EC.Application.Case.Get;
using EC.Application.Dto;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EC.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class CaseController : ControllerBase
{
    private readonly IMediator _mediator;

    public CaseController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CreateCase([FromBody] CreateCaseDto createCaseDto)
    {
        var cmd = new CreateCaseCommand() { Name = createCaseDto.Name, CaseType = createCaseDto.CaseType, City = createCaseDto.Address.City };
        await _mediator.Send(cmd);
        return CreatedAtAction(nameof(GetCase), null);
    }

    [HttpGet]
    public async Task<IActionResult> GetCase()
    {
        var result = await _mediator.Send(new GetCaseQuery() { });
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetCaseById(Guid id)
    {
        var result = await _mediator.Send(new GetCaseByIdQuery { Id = id });
        return result is null ? NotFound() : Ok(result);
    }
}
