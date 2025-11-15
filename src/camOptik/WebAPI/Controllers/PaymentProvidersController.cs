using Application.Features.PaymentProviders.Commands.Create;
using Application.Features.PaymentProviders.Commands.Delete;
using Application.Features.PaymentProviders.Commands.Update;
using Application.Features.PaymentProviders.Queries.GetById;
using Application.Features.PaymentProviders.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PaymentProvidersController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedPaymentProviderResponse>> Add([FromBody] CreatePaymentProviderCommand command)
    {
        CreatedPaymentProviderResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedPaymentProviderResponse>> Update([FromBody] UpdatePaymentProviderCommand command)
    {
        UpdatedPaymentProviderResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedPaymentProviderResponse>> Delete([FromRoute] int id)
    {
        DeletePaymentProviderCommand command = new() { Id = id };

        DeletedPaymentProviderResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdPaymentProviderResponse>> GetById([FromRoute] int id)
    {
        GetByIdPaymentProviderQuery query = new() { Id = id };

        GetByIdPaymentProviderResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListPaymentProviderListItemDto>>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListPaymentProviderQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListPaymentProviderListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}