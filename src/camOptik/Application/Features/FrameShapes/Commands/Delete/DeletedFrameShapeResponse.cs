using NArchitecture.Core.Application.Responses;

namespace Application.Features.FrameShapes.Commands.Delete;

public class DeletedFrameShapeResponse : IResponse
{
    public Guid Id { get; set; }
}