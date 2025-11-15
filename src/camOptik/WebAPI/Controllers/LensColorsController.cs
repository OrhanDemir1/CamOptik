using Application.Features.LensColors.Commands.Create;
using Application.Features.LensColors.Commands.Delete;
using Application.Features.LensColors.Commands.Update;
using Application.Features.LensColors.Queries.GetById;
using Application.Features.LensColors.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LensColorsController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedLensColorResponse>> Add([FromBody] CreateLensColorCommand command)
    {
        CreatedLensColorResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedLensColorResponse>> Update([FromBody] UpdateLensColorCommand command)
    {
        UpdatedLensColorResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedLensColorResponse>> Delete([FromRoute] Guid id)
    {
        DeleteLensColorCommand command = new() { Id = id };

        DeletedLensColorResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdLensColorResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdLensColorQuery query = new() { Id = id };

        GetByIdLensColorResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListLensColorListItemDto>>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListLensColorQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListLensColorListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}