using NArchitecture.Core.Application.Responses;

namespace Application.Features.Neighbourhoods.Queries.GetById;

public class GetByIdNeighbourhoodResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid CountyId { get; set; }
    public string CountyName { get; set; }
    public string Name { get; set; }
}