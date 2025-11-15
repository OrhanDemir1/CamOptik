using NArchitecture.Core.Application.Responses;

namespace Application.Features.AgeSegments.Commands.Create;

public class CreatedAgeSegmentResponse : IResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
}