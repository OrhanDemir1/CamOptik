using NArchitecture.Core.Application.Responses;

namespace Application.Features.Counties.Commands.Create;

public class CreatedCountyResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid CityId { get; set; }
    public string Name { get; set; }
}