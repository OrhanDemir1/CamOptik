using Application.Features.Counties.Commands.Create;
using Application.Features.Counties.Commands.Delete;
using Application.Features.Counties.Commands.Update;
using Application.Features.Counties.Queries.GetById;
using Application.Features.Counties.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CountiesController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedCountyResponse>> Add([FromBody] CreateCountyCommand command)
    {
        CreatedCountyResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedCountyResponse>> Update([FromBody] UpdateCountyCommand command)
    {
        UpdatedCountyResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedCountyResponse>> Delete([FromRoute] Guid id)
    {
        DeleteCountyCommand command = new() { Id = id };

        DeletedCountyResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdCountyResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdCountyQuery query = new() { Id = id };

        GetByIdCountyResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListCountyListItemDto>>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListCountyQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListCountyListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}