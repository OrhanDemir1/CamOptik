using Application.Features.AgeSegments.Commands.Create;
using Application.Features.AgeSegments.Commands.Delete;
using Application.Features.AgeSegments.Commands.Update;
using Application.Features.AgeSegments.Queries.GetById;
using Application.Features.AgeSegments.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AgeSegmentsController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedAgeSegmentResponse>> Add([FromBody] CreateAgeSegmentCommand command)
    {
        CreatedAgeSegmentResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedAgeSegmentResponse>> Update([FromBody] UpdateAgeSegmentCommand command)
    {
        UpdatedAgeSegmentResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedAgeSegmentResponse>> Delete([FromRoute] Guid id)
    {
        DeleteAgeSegmentCommand command = new() { Id = id };

        DeletedAgeSegmentResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdAgeSegmentResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdAgeSegmentQuery query = new() { Id = id };

        GetByIdAgeSegmentResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListAgeSegmentListItemDto>>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListAgeSegmentQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListAgeSegmentListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}