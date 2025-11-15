using NArchitecture.Core.Application.Responses;

namespace Application.Features.Counties.Queries.GetById;

public class GetByIdCountyResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid CityId { get; set; }
    public string CityName { get; set; }
    public string Name { get; set; }
}