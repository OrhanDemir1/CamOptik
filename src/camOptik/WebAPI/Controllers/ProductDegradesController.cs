using Application.Features.ProductDegrades.Commands.Create;
using Application.Features.ProductDegrades.Commands.Delete;
using Application.Features.ProductDegrades.Commands.Update;
using Application.Features.ProductDegrades.Queries.GetById;
using Application.Features.ProductDegrades.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductDegradesController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedProductDegradeResponse>> Add([FromBody] CreateProductDegradeCommand command)
    {
        CreatedProductDegradeResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedProductDegradeResponse>> Update([FromBody] UpdateProductDegradeCommand command)
    {
        UpdatedProductDegradeResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedProductDegradeResponse>> Delete([FromRoute] Guid id)
    {
        DeleteProductDegradeCommand command = new() { Id = id };

        DeletedProductDegradeResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdProductDegradeResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdProductDegradeQuery query = new() { Id = id };

        GetByIdProductDegradeResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListProductDegradeListItemDto>>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListProductDegradeQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListProductDegradeListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}