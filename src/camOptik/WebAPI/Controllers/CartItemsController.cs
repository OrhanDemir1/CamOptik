using Application.Features.CartItems.Commands.Create;
using Application.Features.CartItems.Commands.Delete;
using Application.Features.CartItems.Commands.Update;
using Application.Features.CartItems.Queries.GetById;
using Application.Features.CartItems.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CartItemsController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedCartItemResponse>> Add([FromBody] CreateCartItemCommand command)
    {
        CreatedCartItemResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedCartItemResponse>> Update([FromBody] UpdateCartItemCommand command)
    {
        UpdatedCartItemResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedCartItemResponse>> Delete([FromRoute] Guid id)
    {
        DeleteCartItemCommand command = new() { Id = id };

        DeletedCartItemResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdCartItemResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdCartItemQuery query = new() { Id = id };

        GetByIdCartItemResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListCartItemListItemDto>>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListCartItemQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListCartItemListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}