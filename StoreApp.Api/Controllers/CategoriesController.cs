using MediatR;
using Microsoft.AspNetCore.Mvc;
using StoreApp.Application.Features.Categories.Commands.CreateCategory;
using StoreApp.Application.Features.Categories.Queries.GetCategoryList;

namespace StoreApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly IMediator _mediator;

    public CategoriesController(IMediator mediator)
    {
        _mediator = mediator;
    }


    [HttpPost]
    public async Task<IActionResult> Create(
        CreateCategoryCommand command,
        CancellationToken cancellationToken
    )
    {
        var result = await _mediator.Send(
            command, cancellationToken
        );

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> ReadList(
        [FromQuery] GetCategoryListQuery query,
        CancellationToken cancellationToken
    )
    {
        var result = await _mediator.Send(query, cancellationToken);

        return Ok(result);
    }


}
