using Application.Features.Genders.Commands.Create;
using Application.Features.Genders.Commands.Delete;
using Application.Features.Genders.Commands.Update;
using Application.Features.Genders.Queries.GetById;
using Application.Features.Genders.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class GendersController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedGenderResponse>> Add([FromBody] CreateGenderCommand command)
    {
        CreatedGenderResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedGenderResponse>> Update([FromBody] UpdateGenderCommand command)
    {
        UpdatedGenderResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedGenderResponse>> Delete([FromRoute] int id)
    {
        DeleteGenderCommand command = new() { Id = id };

        DeletedGenderResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdGenderResponse>> GetById([FromRoute] int id)
    {
        GetByIdGenderQuery query = new() { Id = id };

        GetByIdGenderResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListGenderListItemDto>>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListGenderQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListGenderListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}