using NArchitecture.Core.Application.Responses;

namespace Application.Features.Counties.Commands.Update;

public class UpdatedCountyResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid CityId { get; set; }
    public string Name { get; set; }
}