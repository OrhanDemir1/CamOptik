using Application.Features.Streets.Commands.Create;
using Application.Features.Streets.Commands.Delete;
using Application.Features.Streets.Commands.Update;
using Application.Features.Streets.Queries.GetById;
using Application.Features.Streets.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StreetsController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedStreetResponse>> Add([FromBody] CreateStreetCommand command)
    {
        CreatedStreetResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedStreetResponse>> Update([FromBody] UpdateStreetCommand command)
    {
        UpdatedStreetResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedStreetResponse>> Delete([FromRoute] Guid id)
    {
        DeleteStreetCommand command = new() { Id = id };

        DeletedStreetResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdStreetResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdStreetQuery query = new() { Id = id };

        GetByIdStreetResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListStreetListItemDto>>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListStreetQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListStreetListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}