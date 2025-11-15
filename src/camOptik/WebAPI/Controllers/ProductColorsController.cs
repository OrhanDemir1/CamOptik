using Application.Features.ProductColors.Commands.Create;
using Application.Features.ProductColors.Commands.Delete;
using Application.Features.ProductColors.Commands.Update;
using Application.Features.ProductColors.Queries.GetById;
using Application.Features.ProductColors.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductColorsController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedProductColorResponse>> Add([FromBody] CreateProductColorCommand command)
    {
        CreatedProductColorResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedProductColorResponse>> Update([FromBody] UpdateProductColorCommand command)
    {
        UpdatedProductColorResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedProductColorResponse>> Delete([FromRoute] Guid id)
    {
        DeleteProductColorCommand command = new() { Id = id };

        DeletedProductColorResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdProductColorResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdProductColorQuery query = new() { Id = id };

        GetByIdProductColorResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListProductColorListItemDto>>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListProductColorQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListProductColorListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}