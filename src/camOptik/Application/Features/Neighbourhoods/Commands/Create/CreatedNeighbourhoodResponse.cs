using NArchitecture.Core.Application.Responses;

namespace Application.Features.Neighbourhoods.Commands.Create;

public class CreatedNeighbourhoodResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid CountyId { get; set; }
    public string Name { get; set; }
}