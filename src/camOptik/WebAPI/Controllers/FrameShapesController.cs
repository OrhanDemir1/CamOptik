using Application.Features.FrameShapes.Commands.Create;
using Application.Features.FrameShapes.Commands.Delete;
using Application.Features.FrameShapes.Commands.Update;
using Application.Features.FrameShapes.Queries.GetById;
using Application.Features.FrameShapes.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class FrameShapesController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedFrameShapeResponse>> Add([FromBody] CreateFrameShapeCommand command)
    {
        CreatedFrameShapeResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedFrameShapeResponse>> Update([FromBody] UpdateFrameShapeCommand command)
    {
        UpdatedFrameShapeResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedFrameShapeResponse>> Delete([FromRoute] Guid id)
    {
        DeleteFrameShapeCommand command = new() { Id = id };

        DeletedFrameShapeResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdFrameShapeResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdFrameShapeQuery query = new() { Id = id };

        GetByIdFrameShapeResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListFrameShapeListItemDto>>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListFrameShapeQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListFrameShapeListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}