using Application.Features.PaymentLogs.Commands.Create;
using Application.Features.PaymentLogs.Commands.Delete;
using Application.Features.PaymentLogs.Commands.Update;
using Application.Features.PaymentLogs.Queries.GetById;
using Application.Features.PaymentLogs.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PaymentLogsController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedPaymentLogResponse>> Add([FromBody] CreatePaymentLogCommand command)
    {
        CreatedPaymentLogResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedPaymentLogResponse>> Update([FromBody] UpdatePaymentLogCommand command)
    {
        UpdatedPaymentLogResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedPaymentLogResponse>> Delete([FromRoute] Guid id)
    {
        DeletePaymentLogCommand command = new() { Id = id };

        DeletedPaymentLogResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdPaymentLogResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdPaymentLogQuery query = new() { Id = id };

        GetByIdPaymentLogResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListPaymentLogListItemDto>>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListPaymentLogQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListPaymentLogListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}