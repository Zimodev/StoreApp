using MediatR;
using Microsoft.AspNetCore.Mvc;
using StoreApp.Application.Features.Products.Commands.CreateProduct;
using StoreApp.Application.Features.Products.Commands.DeleteProduct;
using StoreApp.Application.Features.Products.Commands.UpdateProduct;
using StoreApp.Application.Features.Products.Queries.GetProductById;
using StoreApp.Application.Features.Products.Queries.GetProductList;

namespace StoreApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create
    (CreateProductCommand command,
    CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ReadOne
    (int id, CancellationToken cancellationToken)
    {
        var query = new GetProductByIdQuery(id);

        var result = await _mediator.Send(query, cancellationToken);

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> ReadList
    ([FromQuery] GetProductListQuery query,
    CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(query, cancellationToken);

        return Ok(result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update
    (int id,
    UpdateProductCommand command,
    CancellationToken cancellationToken)
    {
        if (id != command.Id)
        {
            return BadRequest();
        }

        var result = await _mediator.Send(command, cancellationToken);

        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete
    (int id,
    CancellationToken cancellationToken)
    {
        await _mediator.Send(
            new DeleteProductCommand(id),
            cancellationToken
        );

        return NoContent();
    }

}