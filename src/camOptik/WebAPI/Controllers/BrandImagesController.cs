using Application.Features.BrandImages.Commands.Create;
using Application.Features.BrandImages.Commands.Delete;
using Application.Features.BrandImages.Commands.Update;
using Application.Features.BrandImages.Queries.GetById;
using Application.Features.BrandImages.Queries.GetList;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BrandImagesController : BaseController
{
    [HttpPost]
    public async Task<ActionResult<CreatedBrandImageResponse>> Add([FromForm] CreateBrandImageCommand command)
    {
        CreatedBrandImageResponse response = await Mediator.Send(command);

        return CreatedAtAction(nameof(GetById), new { response.Id }, response);
    }

    [HttpPut]   
    public async Task<ActionResult<UpdatedBrandImageResponse>> Update([FromForm] UpdateBrandImageCommand command)
    {
        UpdatedBrandImageResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<DeletedBrandImageResponse>> Delete([FromRoute] Guid id)
    {
        DeleteBrandImageCommand command = new() { Id = id };

        DeletedBrandImageResponse response = await Mediator.Send(command);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GetByIdBrandImageResponse>> GetById([FromRoute] Guid id)
    {
        GetByIdBrandImageQuery query = new() { Id = id };

        GetByIdBrandImageResponse response = await Mediator.Send(query);

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GetListResponse<GetListBrandImageListItemDto>>> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListBrandImageQuery query = new() { PageRequest = pageRequest };

        GetListResponse<GetListBrandImageListItemDto> response = await Mediator.Send(query);

        return Ok(response);
    }
}