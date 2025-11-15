using Application.Features.CardBinInfoes.Commands.Create;
using Application.Features.CardBinInfoes.Commands.Delete;
using Application.Features.CardBinInfoes.Commands.Update;
using Application.Features.CardBinInfoes.Queries.GetById;
using Application.Features.CardBinInfoes.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CardBinInfoesController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedCardBinInfoResponse>> Add([FromBody] CreateCardBinInfoCommand command)
    {
        CreatedCardBinInfoResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedCardBinInfoResponse>> Update([FromBody] UpdateCardBinInfoCommand command)
    {
        UpdatedCardBinInfoResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedCardBinInfoResponse>> Delete([FromRoute] Guid id)
    {
        DeleteCardBinInfoCommand command = new() { Id = id };

        DeletedCardBinInfoResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdCardBinInfoResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdCardBinInfoQuery query = new() { Id = id };

        GetByIdCardBinInfoResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListCardBinInfoListItemDto>>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListCardBinInfoQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListCardBinInfoListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}