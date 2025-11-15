using NArchitecture.Core.Application.Responses;

namespace Application.Features.FrameInfoes.Commands.Create;

public class CreatedFrameInfoResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid FrameColorId { get; set; }
    public Guid FrameShapeId { get; set; }
    public Guid FrameMaterialId { get; set; }
}