using NArchitecture.Core.Application.Dtos;

namespace Application.Features.LensColors.Queries.GetList;

public class GetListLensColorListItemDto : IDto
{
    public Guid Id { get; set; }
    public Guid ColorId { get; set; }
    public string ColorName { get; set; }
}