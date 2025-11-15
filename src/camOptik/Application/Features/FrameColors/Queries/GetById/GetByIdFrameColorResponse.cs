using NArchitecture.Core.Application.Responses;

namespace Application.Features.FrameColors.Queries.GetById;

public class GetByIdFrameColorResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid ColorId { get; set; }
    public string ColorName { get; set; }
}