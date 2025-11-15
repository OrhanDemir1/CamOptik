using NArchitecture.Core.Application.Responses;

namespace Application.Features.Streets.Commands.Update;

public class UpdatedStreetResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid NeighbourhoodId { get; set; }
    public string Name { get; set; }
}