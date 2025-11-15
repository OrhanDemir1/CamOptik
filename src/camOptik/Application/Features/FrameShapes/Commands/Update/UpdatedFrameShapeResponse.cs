using NArchitecture.Core.Application.Responses;

namespace Application.Features.FrameShapes.Commands.Update;

public class UpdatedFrameShapeResponse : IResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}