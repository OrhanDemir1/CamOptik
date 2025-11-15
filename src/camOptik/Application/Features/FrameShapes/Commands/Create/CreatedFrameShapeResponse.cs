using NArchitecture.Core.Application.Responses;

namespace Application.Features.FrameShapes.Commands.Create;

public class CreatedFrameShapeResponse : IResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}