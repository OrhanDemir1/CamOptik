using Application.Features.LensMaterials.Commands.Create;
using Application.Features.LensMaterials.Commands.Delete;
using Application.Features.LensMaterials.Commands.Update;
using Application.Features.LensMaterials.Queries.GetById;
using Application.Features.LensMaterials.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LensMaterialsController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedLensMaterialResponse>> Add([FromBody] CreateLensMaterialCommand command)
    {
        CreatedLensMaterialResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedLensMaterialResponse>> Update([FromBody] UpdateLensMaterialCommand command)
    {
        UpdatedLensMaterialResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedLensMaterialResponse>> Delete([FromRoute] Guid id)
    {
        DeleteLensMaterialCommand command = new() { Id = id };

        DeletedLensMaterialResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdLensMaterialResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdLensMaterialQuery query = new() { Id = id };

        GetByIdLensMaterialResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListLensMaterialListItemDto>>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListLensMaterialQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListLensMaterialListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}