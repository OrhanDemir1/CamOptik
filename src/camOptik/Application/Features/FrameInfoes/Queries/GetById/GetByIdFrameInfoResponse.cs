using NArchitecture.Core.Application.Responses;

namespace Application.Features.FrameInfoes.Queries.GetById;

public class GetByIdFrameInfoResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid FrameColorId { get; set; }
    public Guid FrameShapeId { get; set; }
    public Guid FrameMaterialId { get; set; }
    public string FrameColorName { get; set; }
    public string FrameShapeName { get; set; }
    public string FrameMaterialName { get; set; }
}