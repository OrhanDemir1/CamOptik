using NArchitecture.Core.Application.Dtos;

namespace Application.Features.FrameInfoes.Queries.GetList;

public class GetListFrameInfoListItemDto : IDto
{
    public Guid Id { get; set; }
    public Guid FrameColorId { get; set; }
    public Guid FrameShapeId { get; set; }
    public Guid FrameMaterialId { get; set; }
    public string FrameColorName { get; set; }
    public string FrameShapeName { get; set; }
    public string FrameMaterialName { get; set; }
}