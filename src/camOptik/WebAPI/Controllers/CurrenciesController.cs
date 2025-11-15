using Application.Features.Currencies.Commands.Create;
using Application.Features.Currencies.Commands.Delete;
using Application.Features.Currencies.Commands.Update;
using Application.Features.Currencies.Queries.GetById;
using Application.Features.Currencies.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CurrenciesController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedCurrencyResponse>> Add([FromBody] CreateCurrencyCommand command)
    {
        CreatedCurrencyResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedCurrencyResponse>> Update([FromBody] UpdateCurrencyCommand command)
    {
        UpdatedCurrencyResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedCurrencyResponse>> Delete([FromRoute] int id)
    {
        DeleteCurrencyCommand command = new() { Id = id };

        DeletedCurrencyResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdCurrencyResponse>> GetById([FromRoute] int id)
    {
        GetByIdCurrencyQuery query = new() { Id = id };

        GetByIdCurrencyResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListCurrencyListItemDto>>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListCurrencyQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListCurrencyListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}