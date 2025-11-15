using NArchitecture.Core.Application.Dtos;

namespace Application.Features.ProductColors.Queries.GetList;

public class GetListProductColorListItemDto : IDto
{
    public Guid Id { get; set; }
    public Guid ColorId { get; set; }
    public string ColorName { get; set; }
}