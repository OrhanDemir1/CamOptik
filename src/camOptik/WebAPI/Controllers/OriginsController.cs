using Application.Features.Origins.Commands.Create;
using Application.Features.Origins.Commands.Delete;
using Application.Features.Origins.Commands.Update;
using Application.Features.Origins.Queries.GetById;
using Application.Features.Origins.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OriginsController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedOriginResponse>> Add([FromBody] CreateOriginCommand command)
    {
        CreatedOriginResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedOriginResponse>> Update([FromBody] UpdateOriginCommand command)
    {
        UpdatedOriginResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedOriginResponse>> Delete([FromRoute] Guid id)
    {
        DeleteOriginCommand command = new() { Id = id };

        DeletedOriginResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdOriginResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdOriginQuery query = new() { Id = id };

        GetByIdOriginResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListOriginListItemDto>>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListOriginQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListOriginListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}