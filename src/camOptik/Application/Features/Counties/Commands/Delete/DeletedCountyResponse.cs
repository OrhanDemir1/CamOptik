using NArchitecture.Core.Application.Responses;

namespace Application.Features.Counties.Commands.Delete;

public class DeletedCountyResponse : IResponse
{
    public Guid Id { get; set; }
}