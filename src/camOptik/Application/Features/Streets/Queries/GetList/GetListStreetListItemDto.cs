using NArchitecture.Core.Application.Dtos;

namespace Application.Features.Streets.Queries.GetList;

public class GetListStreetListItemDto : IDto
{
    public Guid Id { get; set; }
    public Guid NeighbourhoodId { get; set; }
    public string NeighbourhoodName { get; set; }
    public string Name { get; set; }
}