using NArchitecture.Core.Application.Responses;

namespace Application.Features.Streets.Queries.GetById;

public class GetByIdStreetResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid NeighbourhoodId { get; set; }
    public string NeighbourhoodName { get; set; }
    public string Name { get; set; }
}