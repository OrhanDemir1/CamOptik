using NArchitecture.Core.Application.Responses;

namespace Application.Features.FrameShapes.Queries.GetById;

public class GetByIdFrameShapeResponse : IResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}