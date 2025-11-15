using Application.Features.ProductDetails.Commands.Create;
using Application.Features.ProductDetails.Commands.Delete;
using Application.Features.ProductDetails.Commands.Update;
using Application.Features.ProductDetails.Queries.GetById;
using Application.Features.ProductDetails.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductDetailsController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedProductDetailResponse>> Add([FromBody] CreateProductDetailCommand command)
    {
        CreatedProductDetailResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedProductDetailResponse>> Update([FromBody] UpdateProductDetailCommand command)
    {
        UpdatedProductDetailResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedProductDetailResponse>> Delete([FromRoute] Guid id)
    {
        DeleteProductDetailCommand command = new() { Id = id };

        DeletedProductDetailResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdProductDetailResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdProductDetailQuery query = new() { Id = id };

        GetByIdProductDetailResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListProductDetailListItemDto>>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListProductDetailQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListProductDetailListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}