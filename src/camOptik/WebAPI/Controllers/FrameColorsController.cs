using Application.Features.FrameColors.Commands.Create;
using Application.Features.FrameColors.Commands.Delete;
using Application.Features.FrameColors.Commands.Update;
using Application.Features.FrameColors.Queries.GetById;
using Application.Features.FrameColors.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class FrameColorsController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedFrameColorResponse>> Add([FromBody] CreateFrameColorCommand command)
    {
        CreatedFrameColorResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedFrameColorResponse>> Update([FromBody] UpdateFrameColorCommand command)
    {
        UpdatedFrameColorResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedFrameColorResponse>> Delete([FromRoute] Guid id)
    {
        DeleteFrameColorCommand command = new() { Id = id };

        DeletedFrameColorResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdFrameColorResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdFrameColorQuery query = new() { Id = id };

        GetByIdFrameColorResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListFrameColorListItemDto>>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListFrameColorQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListFrameColorListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}