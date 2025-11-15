using Application.Features.Neighbourhoods.Commands.Create;
using Application.Features.Neighbourhoods.Commands.Delete;
using Application.Features.Neighbourhoods.Commands.Update;
using Application.Features.Neighbourhoods.Queries.GetById;
using Application.Features.Neighbourhoods.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class NeighbourhoodsController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedNeighbourhoodResponse>> Add([FromBody] CreateNeighbourhoodCommand command)
    {
        CreatedNeighbourhoodResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedNeighbourhoodResponse>> Update([FromBody] UpdateNeighbourhoodCommand command)
    {
        UpdatedNeighbourhoodResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedNeighbourhoodResponse>> Delete([FromRoute] Guid id)
    {
        DeleteNeighbourhoodCommand command = new() { Id = id };

        DeletedNeighbourhoodResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdNeighbourhoodResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdNeighbourhoodQuery query = new() { Id = id };

        GetByIdNeighbourhoodResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListNeighbourhoodListItemDto>>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListNeighbourhoodQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListNeighbourhoodListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}