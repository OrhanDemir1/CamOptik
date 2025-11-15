using Application.Features.CustomerAddresses.Commands.Create;
using Application.Features.CustomerAddresses.Commands.Delete;
using Application.Features.CustomerAddresses.Commands.Update;
using Application.Features.CustomerAddresses.Queries.GetById;
using Application.Features.CustomerAddresses.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CustomerAddressesController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedCustomerAddressResponse>> Add([FromBody] CreateCustomerAddressCommand command)
    {
        CreatedCustomerAddressResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut]
    public async Task<ActionResult<UpdatedCustomerAddressResponse>> Update([FromBody] UpdateCustomerAddressCommand command)
    {
        UpdatedCustomerAddressResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedCustomerAddressResponse>> Delete([FromRoute] Guid id)
    {
        DeleteCustomerAddressCommand command = new() { Id = id };

        DeletedCustomerAddressResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdCustomerAddressResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdCustomerAddressQuery query = new() { Id = id };

        GetByIdCustomerAddressResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListCustomerAddressListItemDto>>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListCustomerAddressQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListCustomerAddressListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}