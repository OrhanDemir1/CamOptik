using Application.Features.ProductDetailProperties.Commands.Create;
using Application.Features.ProductDetailProperties.Commands.Delete;
using Application.Features.ProductDetailProperties.Commands.Update;
using Application.Features.ProductDetailProperties.Queries.GetById;
using Application.Features.ProductDetailProperties.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductDetailPropertiesController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedProductDetailPropertyResponse>> Add([FromBody] CreateProductDetailPropertyCommand command)
    {
        CreatedProductDetailPropertyResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedProductDetailPropertyResponse>> Update([FromBody] UpdateProductDetailPropertyCommand command)
    {
        UpdatedProductDetailPropertyResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedProductDetailPropertyResponse>> Delete([FromRoute] Guid id)
    {
        DeleteProductDetailPropertyCommand command = new() { Id = id };

        DeletedProductDetailPropertyResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdProductDetailPropertyResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdProductDetailPropertyQuery query = new() { Id = id };

        GetByIdProductDetailPropertyResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListProductDetailPropertyListItemDto>>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListProductDetailPropertyQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListProductDetailPropertyListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}