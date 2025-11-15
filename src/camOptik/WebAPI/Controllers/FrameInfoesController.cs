using Application.Features.FrameInfoes.Commands.Create;
using Application.Features.FrameInfoes.Commands.Delete;
using Application.Features.FrameInfoes.Commands.Update;
using Application.Features.FrameInfoes.Queries.GetById;
using Application.Features.FrameInfoes.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class FrameInfoesController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedFrameInfoResponse>> Add([FromBody] CreateFrameInfoCommand command)
    {
        CreatedFrameInfoResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedFrameInfoResponse>> Update([FromBody] UpdateFrameInfoCommand command)
    {
        UpdatedFrameInfoResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedFrameInfoResponse>> Delete([FromRoute] Guid id)
    {
        DeleteFrameInfoCommand command = new() { Id = id };

        DeletedFrameInfoResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdFrameInfoResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdFrameInfoQuery query = new() { Id = id };

        GetByIdFrameInfoResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListFrameInfoListItemDto>>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListFrameInfoQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListFrameInfoListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}