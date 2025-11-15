using Application.Features.Materials.Commands.Create;
using Application.Features.Materials.Commands.Delete;
using Application.Features.Materials.Commands.Update;
using Application.Features.Materials.Queries.GetById;
using Application.Features.Materials.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MaterialsController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedMaterialResponse>> Add([FromBody] CreateMaterialCommand command)
    {
        CreatedMaterialResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedMaterialResponse>> Update([FromBody] UpdateMaterialCommand command)
    {
        UpdatedMaterialResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedMaterialResponse>> Delete([FromRoute] Guid id)
    {
        DeleteMaterialCommand command = new() { Id = id };

        DeletedMaterialResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdMaterialResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdMaterialQuery query = new() { Id = id };

        GetByIdMaterialResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListMaterialListItemDto>>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListMaterialQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListMaterialListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}