using MediatR;
using Microsoft.AspNetCore.Mvc;
using StoreApp.Application.Features.Customers.Commands.CreateCustomer;
using StoreApp.Application.Features.Customers.Commands.DeleteCustomer;
using StoreApp.Application.Features.Customers.Commands.UpdateCustomer;
using StoreApp.Application.Features.Customers.Queries.GetCustomerById;
using StoreApp.Application.Features.Customers.Queries.GetCustomerList;

namespace StoreApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly IMediator _mediator;

    public CustomersController(IMediator mediator)
    {
        _mediator = mediator;
    }


    [HttpPost]
    public async Task<IActionResult> Create(
        CreateCustomerCommand command,
        CancellationToken cancellationToken
    )
    {
        var result = await _mediator.Send(
            command, cancellationToken
        );

        return Ok(result);

    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ReadOne
    (int id, CancellationToken cancellationToken)
    {
        var query = new GetCustomerByIdQuery(id);

        var result = await _mediator.Send(query, cancellationToken);

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> ReadList
    ([FromQuery] GetCustomerListQuery query,
    CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(query, cancellationToken);

        return Ok(result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateCustomerCommand command,
        CancellationToken cancellationToken
    )
    {
        if(id != command.Id)
        {
            return BadRequest();
        }

        var result = await _mediator.Send(command, cancellationToken);

        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id, CancellationToken cancellationToken
    )
    {
        await _mediator.Send(
            new DeleteCustomerCommand(id),
            cancellationToken
        );

        return NoContent();
    }



}