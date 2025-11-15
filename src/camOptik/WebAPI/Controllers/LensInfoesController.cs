using Application.Features.LensInfoes.Commands.Create;
using Application.Features.LensInfoes.Commands.Delete;
using Application.Features.LensInfoes.Commands.Update;
using Application.Features.LensInfoes.Queries.GetById;
using Application.Features.LensInfoes.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LensInfoesController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedLensInfoResponse>> Add([FromBody] CreateLensInfoCommand command)
    {
        CreatedLensInfoResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedLensInfoResponse>> Update([FromBody] UpdateLensInfoCommand command)
    {
        UpdatedLensInfoResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedLensInfoResponse>> Delete([FromRoute] Guid id)
    {
        DeleteLensInfoCommand command = new() { Id = id };

        DeletedLensInfoResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdLensInfoResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdLensInfoQuery query = new() { Id = id };

        GetByIdLensInfoResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListLensInfoListItemDto>>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListLensInfoQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListLensInfoListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}