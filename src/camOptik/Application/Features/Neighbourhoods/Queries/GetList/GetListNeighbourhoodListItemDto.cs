using NArchitecture.Core.Application.Dtos;

namespace Application.Features.Neighbourhoods.Queries.GetList;

public class GetListNeighbourhoodListItemDto : IDto
{
    public Guid Id { get; set; }
    public Guid CountyId { get; set; }
    public string CountyName { get; set; }
    public string Name { get; set; }
}