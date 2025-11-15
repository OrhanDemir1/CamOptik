using Application.Features.ProductUserInfoes.Commands.Create;
using Application.Features.ProductUserInfoes.Commands.Delete;
using Application.Features.ProductUserInfoes.Commands.Update;
using Application.Features.ProductUserInfoes.Queries.GetById;
using Application.Features.ProductUserInfoes.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductUserInfoesController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedProductUserInfoResponse>> Add([FromBody] CreateProductUserInfoCommand command)
    {
        CreatedProductUserInfoResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedProductUserInfoResponse>> Update([FromBody] UpdateProductUserInfoCommand command)
    {
        UpdatedProductUserInfoResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedProductUserInfoResponse>> Delete([FromRoute] Guid id)
    {
        DeleteProductUserInfoCommand command = new() { Id = id };

        DeletedProductUserInfoResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdProductUserInfoResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdProductUserInfoQuery query = new() { Id = id };

        GetByIdProductUserInfoResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListProductUserInfoListItemDto>>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListProductUserInfoQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListProductUserInfoListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}