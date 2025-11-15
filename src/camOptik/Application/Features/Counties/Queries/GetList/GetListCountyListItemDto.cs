using NArchitecture.Core.Application.Dtos;

namespace Application.Features.Counties.Queries.GetList;

public class GetListCountyListItemDto : IDto
{
    public Guid Id { get; set; }
    public Guid CityId { get; set; }
    public string CityName { get; set; }
    public string Name { get; set; }
}