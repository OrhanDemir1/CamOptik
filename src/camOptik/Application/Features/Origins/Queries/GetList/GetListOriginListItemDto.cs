using NArchitecture.Core.Application.Dtos;

namespace Application.Features.Origins.Queries.GetList;

public class GetListOriginListItemDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}