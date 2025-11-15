using NArchitecture.Core.Application.Responses;

namespace Application.Features.FrameInfoes.Commands.Update;

public class UpdatedFrameInfoResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid FrameColorId { get; set; }
    public Guid FrameShapeId { get; set; }
    public Guid FrameMaterialId { get; set; }
}