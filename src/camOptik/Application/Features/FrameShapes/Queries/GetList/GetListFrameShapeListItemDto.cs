using NArchitecture.Core.Application.Dtos;

namespace Application.Features.FrameShapes.Queries.GetList;

public class GetListFrameShapeListItemDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}