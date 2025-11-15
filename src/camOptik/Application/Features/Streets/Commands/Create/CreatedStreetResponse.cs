using NArchitecture.Core.Application.Responses;

namespace Application.Features.Streets.Commands.Create;

public class CreatedStreetResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid NeighbourhoodId { get; set; }
    public string Name { get; set; }
}