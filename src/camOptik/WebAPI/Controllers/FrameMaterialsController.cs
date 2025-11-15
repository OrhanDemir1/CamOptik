using Application.Features.FrameMaterials.Commands.Create;
using Application.Features.FrameMaterials.Commands.Delete;
using Application.Features.FrameMaterials.Commands.Update;
using Application.Features.FrameMaterials.Queries.GetById;
using Application.Features.FrameMaterials.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class FrameMaterialsController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedFrameMaterialResponse>> Add([FromBody] CreateFrameMaterialCommand command)
    {
        CreatedFrameMaterialResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedFrameMaterialResponse>> Update([FromBody] UpdateFrameMaterialCommand command)
    {
        UpdatedFrameMaterialResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedFrameMaterialResponse>> Delete([FromRoute] Guid id)
    {
        DeleteFrameMaterialCommand command = new() { Id = id };

        DeletedFrameMaterialResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdFrameMaterialResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdFrameMaterialQuery query = new() { Id = id };

        GetByIdFrameMaterialResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListFrameMaterialListItemDto>>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListFrameMaterialQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListFrameMaterialListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}