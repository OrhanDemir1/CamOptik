using Application.Features.Carts.Commands.Create;
using Application.Features.Carts.Commands.Delete;
using Application.Features.Carts.Commands.Update;
using Application.Features.Carts.Queries.GetById;
using Application.Features.Carts.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CartsController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedCartResponse>> Add([FromBody] CreateCartCommand command)
    {
        CreatedCartResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedCartResponse>> Update([FromBody] UpdateCartCommand command)
    {
        UpdatedCartResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedCartResponse>> Delete([FromRoute] Guid id)
    {
        DeleteCartCommand command = new() { Id = id };

        DeletedCartResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdCartResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdCartQuery query = new() { Id = id };

        GetByIdCartResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListCartListItemDto>>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListCartQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListCartListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}