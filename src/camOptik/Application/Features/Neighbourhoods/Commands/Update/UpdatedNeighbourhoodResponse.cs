using NArchitecture.Core.Application.Responses;

namespace Application.Features.Neighbourhoods.Commands.Update;

public class UpdatedNeighbourhoodResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid CountyId { get; set; }
    public string Name { get; set; }
}