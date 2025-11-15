using NArchitecture.Core.Application.Dtos;

namespace Application.Features.FrameColors.Queries.GetList;

public class GetListFrameColorListItemDto : IDto
{
    public Guid Id { get; set; }
    public Guid ColorId { get; set; }
    public string ColorName { get; set; }
}