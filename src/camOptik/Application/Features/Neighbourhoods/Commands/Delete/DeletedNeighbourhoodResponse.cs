using NArchitecture.Core.Application.Responses;

namespace Application.Features.Neighbourhoods.Commands.Delete;

public class DeletedNeighbourhoodResponse : IResponse
{
    public Guid Id { get; set; }
}